import 'package:flutter_cache_manager/flutter_cache_manager.dart';
import 'package:http/http.dart' as http;

import '../core/api_client.dart';

/// Keeps images of the API on the disk. They are read through [ApiClient], because they need the access token and the
/// same renewal of an expired one as every other request.
class ApiImageCache extends CacheManager {
  ApiImageCache(ApiClient api) : super(Config('eteren_images', fileService: _ApiFileService(api)));
}

class _ApiFileService extends FileService {
  _ApiFileService(this._api);

  final ApiClient _api;

  @override
  Future<FileServiceResponse> get(String url, {Map<String, String>? headers}) async {
    final response = await _api.getFile(url, headers: headers ?? const {});
    return HttpGetResponse(
      http.StreamedResponse(
        Stream.value(response.bodyBytes),
        response.statusCode,
        contentLength: response.contentLength,
        headers: response.headers,
        request: response.request,
      ),
    );
  }
}
