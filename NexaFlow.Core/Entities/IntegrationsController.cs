[ApiController]
[Route("api/[controller]")]
[Authorize(Policy = "TenantAdminOnly")]
public class IntegrationsController : ControllerBase
{
     GET /api/integrations
    // → جيب كل integrations للـ tenant (بدون الـ credentials في الـ response!)
    // → return: [{ type: "WhatsApp", isEnabled: true, lastTestedAt: "..." }]

    // PUT /api/integrations/{type}
    // Body: { isEnabled: bool, config: { accessToken: "...", phoneNumberId: "..." } }
    // → save/update integration config
    // ⚠ NEVER return the config back to frontend (credentials مش بتترجع)

    // POST /api/integrations/{type}/test
    // → بيبعت test message للـ integration ده
    // WhatsApp: بيبعت "Test message from NexaFlow" للـ number المتحدد
    // Email: بيبعت test email للـ admin email
    // Slack: بيبعت "✅ NexaFlow connected to Slack successfully"
    // → return: { success: bool, message: string }
}