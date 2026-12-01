using Dawn;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Logging;
using OLab.Api.Dto;
using OLab.Api.Endpoints.Player;
using OLab.Api.Model;
using OLab.Azure.Extensions;
using OLab.Azure.Utils;
using OLab.Common.Interfaces;
using OLab.Common.Utils;
using OLab.Data.Interface;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace OLab.Azure.Functions.Player;

public partial class NodesFunction : OLabFunction
{
  private readonly NodesEndpoint _endpoint;

  public NodesFunction(
    ILoggerFactory loggerFactory,
    IOLabConfiguration configuration,
    OLabDBContext dbContext,
    IOLabModuleProvider<IWikiTagModule> wikiTagProvider,
    IOLabModuleProvider<IFileStorageModule> fileStorageProvider) : base(
      configuration,
      dbContext,
      wikiTagProvider,
      fileStorageProvider )
  {
    Guard.Argument( loggerFactory ).NotNull( nameof( loggerFactory ) );

    Logger = OLabLogger.CreateNew<NodesFunction>( loggerFactory );
    _endpoint = new NodesEndpoint(
      Logger,
      configuration,
      dbContext,
      wikiTagProvider,
      fileStorageProvider );
  }

  /// <summary>
  /// Get full map node, with relations
  /// </summary>
  /// <param name="nodeId">Node id (0, if root node)</param>
  /// <returns>MapsNodesFullRelationsDto response</returns>
  [Function( "NodeGet" )]
  public async Task<HttpResponseData> NodeGetAsync(
    [HttpTrigger( AuthorizationLevel.Anonymous, "get", Route = "nodes/{nodeId}" )] HttpRequestData request,
    FunctionContext hostContext, CancellationToken cancellationToken,
    uint nodeId)
  {
    try
    {
      Logger.LogInformation( $"NodeGet" );

      // validate token/setup up common properties
      var auth = GetAuthorization( hostContext );

      var dto = await _endpoint.GetNodeTranslatedAsync( auth, nodeId );
      return request
        .CreateResponse( OLabObjectResult<MapsNodesFullRelationsDto>.Result( dto ) );
    }
    catch ( Exception ex )
    {
      return ProcessException( request, ex, nameof( NodeGetAsync ) );
    }
  }

  /// <summary>
  /// 
  /// </summary>
  /// <param name="id"></param>
  /// <param name="dto"></param>
  /// <returns></returns>
  [Function( "NodePut" )]
  public async Task<HttpResponseData> NodePutAsync(
    [HttpTrigger( AuthorizationLevel.Anonymous, "put", Route = "nodes/{id}" )] HttpRequestData request,
    FunctionContext hostContext, CancellationToken cancellationToken,
    uint id)
  {
    try
    {
      Logger.LogInformation( $"NodePutAsync" );

      // validate token/setup up common properties
      var auth = GetAuthorization( hostContext );
      var body = await request.ParseBodyFromRequestAsync<MapNodesFullDto>( GetLogger() );

      await _endpoint.PutNodeAsync( auth, id, body );
      response = request.CreateNoContentResponse();
      return OLabFunctionResponses.OLabNoContentResponse( request );
    }
    catch ( Exception ex )
    {
      return ProcessException( request, ex, nameof( NodePutAsync ) );
    }
  }

  /// <summary>
  /// 
  /// </summary>
  /// <param name="mapId"></param>
  /// <param name="nodeId"></param>
  /// <param name="data"></param>
  /// <returns></returns>
  [Function( "NodeLinksPost" )]
  public async Task<HttpResponseData> NodeLinksPostAsync(
    [HttpTrigger( AuthorizationLevel.Anonymous, "post", Route = "maps/{mapId}/nodes/{nodeId}/links" )] HttpRequestData request,
    FunctionContext hostContext, CancellationToken cancellationToken,
    uint mapId,
    uint nodeId
  )
  {
    try
    {
      Logger.LogInformation( $"NodeLinksPostAsync" );

      // validate token/setup up common properties
      var auth = GetAuthorization( hostContext );
      var body = await request.ParseBodyFromRequestAsync<MapNodeLinksPostDataDto>( GetLogger() );

      var dto = await _endpoint.PostLinkAsync( auth, mapId,nodeId, body );
      return request
        .CreateResponse( OLabObjectResult<MapNodeLinksPostResponseDto>.Result( dto ) );
    }
    catch ( Exception ex )
    {
      return ProcessException( request, ex, nameof( NodeLinksPostAsync ) );
    }

  }

  /// <summary>
  /// 
  /// </summary>
  /// <param name="mapId"></param>
  /// <param name="data"></param>
  /// <returns></returns>
  [Function( "NodePost" )]
  public async Task<HttpResponseData> NodePostAsync(
    [HttpTrigger( AuthorizationLevel.Anonymous, "post", Route = "nodes/{mapId}" )] HttpRequestData request,
    FunctionContext hostContext, CancellationToken cancellationToken,
    uint mapId
  )
  {
    try
    {
      Logger.LogInformation( $"NodePostAsync" );

      // validate token/setup up common properties
      var auth = GetAuthorization( hostContext );
      var body = await request.ParseBodyFromRequestAsync<MapNodesPostDataDto>( GetLogger() );

      var dto = await _endpoint.PostNodeAsync( auth, mapId, body );
      return request
        .CreateResponse( OLabObjectResult<MapNodesPostResponseDto>.Result( dto ) );
    }
    catch ( Exception ex )
    {
      return ProcessException( request, ex, nameof( NodePostAsync ) );
    }
  }

}
