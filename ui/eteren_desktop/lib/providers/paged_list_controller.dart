import 'dart:async';

import 'package:flutter/foundation.dart';

import '../core/api_exception.dart';
import '../models/paged_result.dart';

typedef PageLoader<T> = Future<PagedResult<T>> Function({required int page, required int pageSize, String? search});

/// State of one list with search and paging. The screen adds its own filters inside [PageLoader] and calls
/// [showFirstPage] when one of them changes.
class PagedListController<T> extends ChangeNotifier {
  PagedListController(this._loadPage) {
    reload();
  }

  static const pageSizes = [10, 20, 50, 100];

  /// Waits until the user stops typing, so one search is sent and not one per letter.
  static const _searchDelay = Duration(milliseconds: 350);

  final PageLoader<T> _loadPage;

  List<T> _items = const [];
  int _totalCount = 0;
  int _page = 1;
  int _pageSize = pageSizes.first;
  String _search = '';
  bool _loading = true;
  String? _error;

  Timer? _searchTimer;
  int _lastRequest = 0;
  bool _disposed = false;

  List<T> get items => _items;
  int get pageSize => _pageSize;
  bool get loading => _loading;
  String? get error => _error;

  bool get hasPrevious => _page > 1;
  bool get hasNext => _page * _pageSize < _totalCount;

  /// For example "11–20 of 46".
  String get rangeText {
    if (_items.isEmpty) {
      return '0 of $_totalCount';
    }
    final first = (_page - 1) * _pageSize + 1;
    return '$first–${first + _items.length - 1} of $_totalCount';
  }

  Future<void> reload() async {
    // Answers can arrive in a different order than the requests; only the newest one counts.
    final request = ++_lastRequest;
    _loading = true;
    _error = null;
    notifyListeners();

    try {
      final result = await _loadPage(page: _page, pageSize: _pageSize, search: _search.isEmpty ? null : _search);
      if (_disposed || request != _lastRequest) {
        return;
      }

      // The last row of the last page was deleted.
      if (result.items.isEmpty && _page > 1) {
        _page = (result.totalCount / _pageSize).ceil().clamp(1, _page - 1);
        await reload();
        return;
      }

      _items = result.items;
      _totalCount = result.totalCount;
    } on ApiException catch (exception) {
      if (_disposed || request != _lastRequest) {
        return;
      }
      _items = const [];
      _totalCount = 0;
      _error = exception.message;
    }

    _loading = false;
    notifyListeners();
  }

  Future<void> showFirstPage() {
    _page = 1;
    return reload();
  }

  /// Shows the newest rows, so a record that was just added is at the top.
  Future<void> clearSearch() {
    _searchTimer?.cancel();
    _search = '';
    return showFirstPage();
  }

  void search(String text) {
    _searchTimer?.cancel();
    _searchTimer = Timer(_searchDelay, () {
      if (text.trim() != _search) {
        _search = text.trim();
        showFirstPage();
      }
    });
  }

  void nextPage() {
    _page++;
    reload();
  }

  void previousPage() {
    _page--;
    reload();
  }

  void changePageSize(int size) {
    _pageSize = size;
    showFirstPage();
  }

  @override
  void dispose() {
    _disposed = true;
    _searchTimer?.cancel();
    super.dispose();
  }
}
