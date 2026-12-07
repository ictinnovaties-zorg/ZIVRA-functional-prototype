/** Minimal unsigned JWT payload decode-compatible token for E2E auth (same claim as backend). */
function base64UrlEncode(json: string): string {
  return btoa(json)
    .replace(/\+/g, "-")
    .replace(/\//g, "_")
    .replace(/=+$/, "");
}

export function buildJwtWithRole(role: string): string {
  const header = base64UrlEncode(JSON.stringify({ alg: "none", typ: "JWT" }));
  const payload = base64UrlEncode(
    JSON.stringify({
      "http://schemas.microsoft.com/ws/2008/06/identity/claims/role": role,
    }),
  );
  return `${header}.${payload}.e2e`;
}
