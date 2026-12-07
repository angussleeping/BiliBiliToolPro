namespace Ray.BiliBiliTool.Agent.BiliBiliAgent.Dtos.ApiApi.VipBigPoint;

/// <summary>
/// Request body for receiving / completing a big-point task.
/// </summary>
/// <remarks>
/// <para>
/// receive/v2 and complete/v2 are App-side endpoints: the server rejects any request that does not
/// carry the client version (<c>build</c>) with <c>6007000 "please update the client"</c>, so the
/// App parameters are inherited from <see cref="BaseAppRequest"/> rather than left out.
/// </para>
/// <para>
/// Property names must match the wire names exactly (<c>taskCode</c>). Refit serializes a
/// UrlEncoded body using the property name as the key and applies no naming policy, so a
/// PascalCase name would be sent verbatim and ignored by the server.
/// </para>
/// </remarks>
public class ReceiveOrCompleteTaskRequest(string taskCode) : BaseAppRequest
{
    /// <summary>
    /// Task code, e.g. ogvwatchnew, filmtab, bonus.
    /// </summary>
    public string taskCode { get; set; } = taskCode;
}
