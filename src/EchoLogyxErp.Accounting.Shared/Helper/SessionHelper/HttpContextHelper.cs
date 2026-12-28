using System.Web;

namespace EchoLogyxErp.Accounting.Shared.Helper.SessionHelper
{
    public static class HttpContextHelper
    {
        public static HttpContext Current => HttpContext.Current;
    }
}