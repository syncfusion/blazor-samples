# Deploying the Blazor demos to Cloudflare

This guide deploys the **.NET 10 Blazor Server demos** (`Blazor-Server-Demos/Blazor_Server_Demos_NET10.csproj`) to a [Cloudflare Container](https://developers.cloudflare.com/containers/), served under `/demos/`. The Blazor WebAssembly demos are covered in [Next: WebAssembly demos](#next-webassembly-demos).

Everything restores from **nuget.org**, using the Syncfusion Blazor package versions pinned in `Common/Blazor_Server_Common_NET10.csproj` (currently **35.2.12**). No private feeds are needed.

> Cloudflare limits, instance types and prices change. Check the [Containers](https://developers.cloudflare.com/containers/) and [Workers limits](https://developers.cloudflare.com/workers/platform/limits/) pages before you size anything for production.

---

## How it works

```text
Browser ──► Worker "blazor-demos" ──► Container (ASP.NET Core on :8080, PathBase=/demos)
            /           → 302 /demos/
            /demos/*    → container (cookie-pinned instance, WebSockets pass through)
            anything else → 404
```

| Piece | Location |
|---|---|
| Worker, container class and routing | `deploy/cloudflare/src/index.ts` |
| Wrangler configuration | `deploy/cloudflare/wrangler.jsonc` |
| Container image | `deploy/cloudflare/container/Dockerfile` |
| Publish script (linux-x64) | `deploy/cloudflare/publish-server.ps1` |

The image is built from the **published output**, not from source, so the Docker build is fast and needs no SDK or package restore.

## App changes that make this work

| Change | Why |
|---|---|
| `Program.cs` calls `UsePathBase` when the `PathBase` setting is set | In a container, nothing else tells the app it lives under `/demos`. Without it, Blazor fails with *"The URI is not contained by the base URI"*. The setting is empty by default, so `dotnet run` at `/` is unchanged. |
| `App.razor` computes `<base href>` from the request's path base | One build works at `/`, under an IIS virtual directory and under `/demos/`, with no rewrite step. |
| `UseStatusCodePagesWithRedirects("~/Error")` | `~` keeps the error redirect inside the path base (`/demos/Error`). |
| `SYNCFUSION_LICENSE_KEY` environment variable (Server demos and WASM host) | Supplies the license key at run time. Without it, the demos show the trial-license banner and dialog. |
| `/p:SyncfusionLicenseKey=<key>` build property (WASM client) | The browser has no environment variables, so the WASM client gets the key at build time. |
| `/p:BUILD_ENV=true` for Release publish | Loads the full themes from `Syncfusion.Blazor.Themes`. This repo doesn't include the per-component sample stylesheets that a plain Release build expects, so without it the components render unstyled. |

## Prerequisites

| Item | Check |
|---|---|
| .NET 10 SDK | `dotnet --list-sdks` shows `10.0.x` |
| Node.js 20 or later | `node --version` |
| A Docker-compatible engine (Docker Engine, Rancher Desktop, Podman, …) | `docker version` returns a server version |
| Cloudflare account on the **Workers Paid** plan | Containers aren't available on the Free plan |
| Cloudflare account ID and API token | See [API token](#api-token) |
| Syncfusion license key (optional, recommended) | Removes the trial-license banner |

## API token

Create an **account API token** in the Cloudflare dashboard (Manage Account → Account API Tokens) with:

| Permission | Needed for |
|---|---|
| Workers Scripts: Edit | Uploading the Worker and its secrets. Without it, the first deploy fails with 403 on `/workers/scripts/<name>/secrets`. |
| Containers: Edit | Pushing the image and creating the container application |
| Account Settings: Read | Wrangler account checks |
| Workers Routes: Edit (zone) | Only when you add a custom-domain route |

Scope it to the one account. Never commit the token or paste it into an issue or log. Set it only in your shell or CI secret store:

```powershell
$env:CLOUDFLARE_ACCOUNT_ID = "<account id>"
$secure = Read-Host "Cloudflare API token" -AsSecureString
$env:CLOUDFLARE_API_TOKEN = [System.Net.NetworkCredential]::new("", $secure).Password
npx wrangler whoami
```

`wrangler deploy` logs in to `registry.cloudflare.com` and stores that login in your Docker config. Run `docker logout registry.cloudflare.com` when you're done. In CI, point `DOCKER_CONFIG` at a per-build temporary folder.

## Step 1 – Publish for Linux

```powershell
cd deploy/cloudflare
npm ci
npm run publish:server
```

`publish-server.ps1` runs:

```powershell
dotnet publish Blazor-Server-Demos/Blazor_Server_Demos_NET10.csproj `
  -c Release -r linux-x64 --self-contained false /p:BUILD_ENV=true `
  -o deploy/cloudflare/container/app
```

- **Framework-dependent:** the base image already contains the ASP.NET Core runtime.
- The Release build runs `Common/AssetMinifier`, which targets .NET 9. The script sets `DOTNET_ROLL_FORWARD=Major` so it runs on the .NET 10 runtime.
- Expect about 7,000 files (640 MB).
- To restore from your own package feed, pass a NuGet.config: `./publish-server.ps1 -NuGetConfig <path>`. Packages then restore into a clean `.nuget-packages` folder, so a package with the same version number from nuget.org is never reused from the global cache.
- The Release build rewrites a few tracked files (`wwwroot/version.js` and some minified assets). Review `git status` and revert them before committing.

## Step 2 – Test the container locally

```powershell
cd deploy/cloudflare/container
docker build --platform linux/amd64 -t blazor-demos:local .
docker run --rm -p 8080:8080 -e SYNCFUSION_LICENSE_KEY="<key>" --name blazor-demos blazor-demos:local
```

Open `http://localhost:8080/demos/` and check:

| Check | Expected |
|---|---|
| Home page, then a sample such as `/demos/datagrid/overview` | Loads styled; `<base href="/demos/">` |
| Refresh on a deep link | Same page reloads |
| DevTools → Network | No 4xx/5xx; `/demos/_blazor` connects over WebSocket |
| Sort a Grid column | Round-trips through the circuit |
| Culture switcher (`de-DE`, `ar`) | Number formats change; `ar` is right to left |
| Unknown path | 302 to `/demos/Error` |
| `docker stats blazor-demos` | Memory at idle and after opening several samples |

**Reference run (Windows 11, linux/amd64):** image 356 MB; first page 2 s after `docker run`; Grid page 0.5 s; about 430 MiB after loading the Grid sample. Earlier tests with several heavy samples reached about 1 GiB, so start with the `standard-1` instance type and size from a load test.

## Step 3 – Deploy

```powershell
cd deploy/cloudflare
npx wrangler secret put SYNCFUSION_LICENSE_KEY   # optional
npm run deploy
```

`wrangler deploy` builds the image with your local engine, pushes it to Cloudflare's registry, and deploys the Worker and container. The first deploy takes a few minutes. Then open:

```text
https://blazor-demos.<your-workers-subdomain>.workers.dev/demos/
```

Stream logs with `npx wrangler tail`.

**License key.** Never put the key in source or in the Dockerfile. Keep it in the Worker secret; the Worker passes it to the container as `SYNCFUSION_LICENSE_KEY`. The container reads it only when it starts, so after you add or change the secret, redeploy a new image or wait for the container to sleep (`sleepAfter`) before checking.

**AI demos (optional).** The AI samples read `API_KEY`, `DEPLOYMENT_NAME` and `END_POINT`. Store them as Worker secrets the same way; the Worker passes them to the container.

### Custom domain

Add a route to `wrangler.jsonc` and give the token **Workers Routes: Edit** on that zone:

```jsonc
"routes": [{ "pattern": "example.com/demos*", "zone_name": "example.com" }]
```

## Configuration reference

| Setting | Where | Default | Notes |
|---|---|---|---|
| `instance_type` | `wrangler.jsonc` | `standard-1` | 1 GiB types are too small for this app |
| `max_instances` | `wrangler.jsonc` | `1` | Raise together with `SHARDS` |
| `SHARDS` | `src/index.ts` | `1` | Instances that share traffic; must be ≤ `max_instances`. Each browser is pinned to one by the `demos_shard` cookie, because a Blazor Server circuit must stay on one instance. |
| `sleepAfter` | `src/index.ts` | `15m` | Shorter is cheaper but gives more cold starts |
| `PathBase` | container env | `/demos` | Set by the Worker and the Dockerfile |
| `DOTNET_gcServer` | Dockerfile | `0` | Workstation GC lowers baseline memory |

## Things to know

- **Restarts drop circuits.** Deploys, sleep and host maintenance end live Blazor sessions; the reconnect dialog asks users to reload.
- **Data Protection keys are per container.** After a restart, old antiforgery cookies fail to decrypt (logged once, harmless). Persist a key ring only if you add authentication.
- **HTTPS redirection** logs *"Failed to determine the https port"* in the container. That's harmless: Cloudflare terminates TLS and the app sees `X-Forwarded-Proto: https`.
- **Linux file names are case-sensitive.** A reference whose casing differs from the file name works on Windows but returns 404 in the container.
- **Cold start.** Measure the first request after `sleepAfter` on Cloudflare; it includes the image pull.

## Clean up a test deployment

```powershell
cd deploy/cloudflare
npx wrangler delete
docker logout registry.cloudflare.com
```

Delete the container application and image in the dashboard (Workers & Pages → Containers) if they remain.

## Next: WebAssembly demos

`Blazor-WASM-Demos` is a server-hosted Blazor Web App (`Blazor_WASM_Demos` + `.Client`). Its host prerenders each page (for per-page titles and meta tags) but has no runtime APIs, so it can be served as **static files from Workers Static Assets** instead of a container:

1. Publish the host with the `/wasm/demos/` path base and run it once at build time.
2. Request every sample URL and save the prerendered HTML.
3. Upload that HTML together with the published `wwwroot` (`_framework`, `_content`) as static assets, with a Worker fallback to `index.html` for client-side routes.

This is planned as a follow-up change.
