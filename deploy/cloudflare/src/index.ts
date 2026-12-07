import { Container, getContainer } from "@cloudflare/containers";

export interface Env {
  DEMOS: DurableObjectNamespace<DemosContainer>;
  // Optional settings, stored as Worker secrets (`wrangler secret put <NAME>`).
  SYNCFUSION_LICENSE_KEY?: string;
  API_KEY?: string;
  DEPLOYMENT_NAME?: string;
  END_POINT?: string;
}

// Number of container instances that share traffic. Must be <= max_instances in wrangler.jsonc.
const SHARDS = 1;
const SHARD_COOKIE = "demos_shard";

export class DemosContainer extends Container<Env> {
  defaultPort = 8080;
  // Shorter is cheaper but gives more cold starts.
  sleepAfter = "15m";

  constructor(ctx: DurableObjectState<{}>, env: Env) {
    super(ctx, env);
    this.envVars = {
      PathBase: "/demos",
      ...(env.SYNCFUSION_LICENSE_KEY ? { SYNCFUSION_LICENSE_KEY: env.SYNCFUSION_LICENSE_KEY } : {}),
      ...(env.API_KEY ? { API_KEY: env.API_KEY } : {}),
      ...(env.DEPLOYMENT_NAME ? { DEPLOYMENT_NAME: env.DEPLOYMENT_NAME } : {}),
      ...(env.END_POINT ? { END_POINT: env.END_POINT } : {}),
    };
  }
}

export default {
  async fetch(request: Request, env: Env): Promise<Response> {
    const url = new URL(request.url);

    if (url.pathname === "/" || url.pathname === "/demos") {
      return Response.redirect(new URL("/demos/", url).toString(), 302);
    }

    if (url.pathname.startsWith("/demos/")) {
      return routeToContainer(request, env);
    }

    return new Response("Not found", { status: 404 });
  },
};

// A Blazor Server circuit must stay on one instance, so each browser is pinned to a shard by cookie.
async function routeToContainer(request: Request, env: Env): Promise<Response> {
  const cookie = request.headers.get("Cookie") ?? "";
  const match = cookie.match(new RegExp(`(?:^|;\s*)${SHARD_COOKIE}=(\d+)`));
  const shard = match ? Number(match[1]) % SHARDS : Math.floor(Math.random() * SHARDS);

  const response = await getContainer(env.DEMOS, `demos-${shard}`).fetch(request);
  if (match || SHARDS === 1 || response.status === 101) {
    return response; // keep the existing pin; never touch WebSocket upgrades
  }

  const pinned = new Response(response.body, response);
  pinned.headers.append("Set-Cookie", `${SHARD_COOKIE}=${shard}; Path=/demos; Secure; HttpOnly; SameSite=Lax`);
  return pinned;
}
