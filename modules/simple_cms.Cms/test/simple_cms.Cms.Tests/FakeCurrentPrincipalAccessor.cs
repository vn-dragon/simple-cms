using System.Collections.Generic;
using System.Security.Claims;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Security.Claims;

namespace simple_cms.Cms;

/// <summary>
/// Signs every test call in as "admin" so the auditing properties (CreatorId,
/// LastModifierId) have a user to record.
/// </summary>
[Dependency(ReplaceServices = true)]
public class FakeCurrentPrincipalAccessor : ThreadCurrentPrincipalAccessor
{
    public static readonly string TestUserId = "2e701e62-0953-4dd3-910b-dc6cc93ccb0d";

    protected override ClaimsPrincipal GetClaimsPrincipal()
    {
        return new ClaimsPrincipal(new ClaimsIdentity(new List<Claim>
        {
            new Claim(AbpClaimTypes.UserId, TestUserId),
            new Claim(AbpClaimTypes.UserName, "admin")
        }, "test"));
    }
}
