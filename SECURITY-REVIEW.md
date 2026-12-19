# Security Review Summary

Read-only review of `VeliKcdmr/SolidCpBridge` at master HEAD `eddade21e0ef32a95b164a4593300752a9bc2e37`.

| Severity | Affected file / area | Evidence / status | Confidence |
|---|---|---|---|
| Critical (historical) | Git history: `a7449959a30344d04a09e12dff192061ea5b7881`, `SolidCpBridge/Web.config` | The parent commit contains a committed SolidCP credential in Git history. It is not present in the current `Web.config` at reviewed HEAD; rotate it immediately if that credential is or was live. | High |
| High | `SolidCpBridge/Web.config`, `SolidCpBridge/Services/SolidCpUserService.cs` | The SolidCP SOAP URL is configured with plain HTTP. HTTPS or an isolated trusted network should be used. WS-Security transport behavior was not verified, so this finding does not assert or rule out SOAP message-level protection. | High for HTTP URL; Medium for exploitability |
| High | Cross-project integration: previously reviewed `VeriLimani.Panel` client and `GET /api/solidcp/users` | The endpoint requires `X-Bridge-Api-Key` matching the server's `SOLIDCP_BRIDGE_API_KEY` environment value and returns `401 Unauthorized` otherwise. The previously reviewed panel client did not send `X-Bridge-Api-Key` or define/use `SolidCP:BridgeApiKey`, so it will receive `401` until adapted. | High |
| Positive control | `SolidCpBridge/Controllers/SolidCpUsersController.cs` | `GET /api/solidcp/users` fails closed when the server key is missing or the request header is missing or mismatched. | High |
| Informational | `SolidCpBridge/Services/SolidCpUserService.cs` | `GetUsersPaged` is requested with a 50-row page size, so the endpoint's list is currently capped at 50. | High |
| Informational | `.github/workflows/build.yml` | The current CI build passed on reviewed HEAD. The workflow performs checkout, NuGet restore, and Release build steps, but has no test step. | High |

## Recommended actions

1. Rotate the historically exposed SolidCP credential immediately if it is live or has been used, and review access logs. Consider repository history cleanup in addition to rotation if the organization assesses the retained secret as a material risk.
2. Move the SolidCP SOAP integration to HTTPS where supported, or isolate it on a trusted network. Verify whether WS-Security and transport protections are active for the actual deployment.
3. Adapt the panel client to send `X-Bridge-Api-Key` from `SolidCP:BridgeApiKey` securely; do not add secrets to source control.
4. Add automated security and endpoint tests, especially key rejection, key acceptance, configuration failure, transport, and response-list behavior. The workflow currently provides build-only coverage.
