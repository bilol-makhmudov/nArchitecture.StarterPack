using System.Net;

namespace ArchForge.Core.Bases;
public abstract class BaseException : Exception
{
    public virtual HttpStatusCode StatusCode => HttpStatusCode.BadRequest;
    protected BaseException(string message) : base(message) { }
}
