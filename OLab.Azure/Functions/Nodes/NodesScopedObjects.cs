using Dawn;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;

using OLab.Api.Dto;
using OLab.Azure.Extensions;
using OLab.Azure.Utils;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace OLab.Azure.Functions.Player;

public partial class NodesFunction : OLabFunction
{
  /// <summary>
  /// 
  /// </summary>
  /// <param name="id"></param>
  /// <returns></returns>
  [Function( "MapNodeScopedObjectsRawGet" )]
  public async Task<HttpResponseData> MapNodeScopedObjectsRawGetAsync(
    [HttpTrigger( AuthorizationLevel.Anonymous, "get", Route = "maps/{mapId}/nodes/{nodeId}/scopedobjects/raw" )] HttpRequestData request,
    FunctionContext hostContext, CancellationToken cancellationToken,
    uint mapId,
    uint nodeId)
  {
    try
    {
      Guard.Argument( request ).NotNull( nameof( request ) );

      Logger.LogInformation( $"NoMapNodeScopedObjectsRawGetdeGet" );

      // validate token/setup up common properties
      var auth = GetAuthorization( hostContext );

      var dto = await _endpoint.GetScopedObjectsAsync(
        mapId,
        nodeId,
        auth,
        request.Headers.ToDictionary( h => h.Key, h => h.Value ),
        false );

      return request
        .CreateResponse( OLabObjectResult<ScopedObjectsDto>.Result( dto ) );
    }
    catch ( Exception ex )
    {
      return ProcessException( request, ex, nameof( MapNodeScopedObjectsRawGetAsync ) );
    }

  }

  /// <summary>
  /// 
  /// </summary>
  /// <param name="id"></param>
  /// <returns></returns>
  [Function( "MapNodeScopedObjectsGet" )]
  public async Task<HttpResponseData> MapNodeScopedObjectsGetAsync(
    [HttpTrigger( AuthorizationLevel.Anonymous, "get", Route = "maps/{mapId}/nodes/{nodeId}/scopedobjects" )] HttpRequestData request,
    FunctionContext hostContext, CancellationToken cancellationToken,
    uint mapId,
    uint nodeId)
  {
    try
    {
      Guard.Argument( request ).NotNull( nameof( request ) );

      Logger.LogInformation( $"MapNodeScopedObjectsGet" );

      // validate token/setup up common properties
      var auth = GetAuthorization( hostContext );

      var dto = await _endpoint.GetScopedObjectsAsync(
        mapId,
        nodeId,
        auth,
        request.Headers.ToDictionary( h => h.Key, h => h.Value ),
        true );

      return request
        .CreateResponse( OLabObjectResult<ScopedObjectsDto>.Result( dto ) );
    }
    catch ( Exception ex )
    {
      return ProcessException( request, ex, nameof( MapNodeScopedObjectsGetAsync ) );
    }

  }
}
