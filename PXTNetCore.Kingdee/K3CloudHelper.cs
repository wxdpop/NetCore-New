
using PXTNetCore.Kingdee.K3Client;

namespace PXTNetCore.Kingdee;

public class K3CloudHelper
{
    public static K3CloudApiClient GetNewK3cloudClient()
    {
        return new(K3IOCServiceCollectionExtensions.Configs);
    }
}
