import 'package:lucide_icons_flutter/lucide_icons.dart';
import 'package:material_ui/material_ui.dart';

import '../core/app_theme.dart';
import '../providers/paged_list_controller.dart';
import 'message_banner.dart';

class ListColumn<T> {
  const ListColumn({
    required this.title,
    required this.cell,
    this.flex = 1,
    this.shortTitle,
    this.sorted = false,
    this.onSort,
  });

  final String title;

  /// Shown in the header instead of [title] when the column is narrow.
  final String? shortTitle;

  /// Whether the list is sorted by this column now.
  final bool sorted;

  /// Sorts by this column; null when the list cannot be sorted by it.
  final VoidCallback? onSort;
  final int flex;
  final Widget Function(T item) cell;
}

/// A table with a toolbar, rows that open a record, and paging.
class PagedListCard<T> extends StatelessWidget {
  const PagedListCard({
    required this.controller,
    required this.toolbar,
    required this.columns,
    required this.onOpen,
    required this.emptyText,
    this.isSelected,
    super.key,
  });

  final PagedListController<T> controller;
  final Widget toolbar;
  final List<ListColumn<T>> columns;
  final ValueChanged<T> onOpen;
  final String emptyText;

  /// Marks the row that is open next to the list.
  final bool Function(T item)? isSelected;

  @override
  Widget build(BuildContext context) {
    return Card(
      clipBehavior: Clip.antiAlias,
      child: ListenableBuilder(
        listenable: controller,
        builder: (context, _) => Column(
          crossAxisAlignment: CrossAxisAlignment.stretch,
          children: [
            Padding(padding: const EdgeInsets.all(AppSpacing.m), child: toolbar),
            _buildHeader(context),
            // Takes the same height whether it is loading or not, so the rows do not jump.
            SizedBox(
              height: AppSpacing.xs,
              child: controller.loading ? const LinearProgressIndicator() : const Divider(),
            ),
            Expanded(child: _buildRows(context)),
            const Divider(),
            _buildPaging(context),
          ],
        ),
      ),
    );
  }

  Widget _buildHeader(BuildContext context) {
    final style = Theme.of(context).textTheme.labelLarge;

    return Container(
      color: AppColors.sidebar,
      padding: const EdgeInsets.symmetric(horizontal: AppSpacing.m, vertical: AppSpacing.m),
      child: Row(
        children: [
          for (final column in columns)
            Expanded(
              flex: column.flex,
              child: column.onSort == null
                  ? Text(column.shortTitle ?? column.title, style: style)
                  : _buildSortButton(column),
            ),
          const SizedBox(width: AppSizes.buttonHeight),
        ],
      ),
    );
  }

  Widget _buildSortButton(ListColumn<T> column) {
    return Align(
      alignment: Alignment.centerLeft,
      child: Tooltip(
        message: column.sorted ? 'Show the newest first' : 'Sort by ${column.title.toLowerCase()}',
        child: InkWell(
          onTap: column.onSort,
          child: Builder(
            builder: (context) => Row(
              mainAxisSize: MainAxisSize.min,
              children: [
                Flexible(child: Text(column.shortTitle ?? column.title, style: Theme.of(context).textTheme.labelLarge)),
                if (column.sorted) const Icon(LucideIcons.arrowDown),
              ],
            ),
          ),
        ),
      ),
    );
  }

  Widget _buildRows(BuildContext context) {
    if (controller.error case final error?) {
      return Center(
        child: Padding(
          padding: const EdgeInsets.all(AppSpacing.l),
          child: Column(
            mainAxisSize: MainAxisSize.min,
            spacing: AppSpacing.m,
            children: [
              MessageBanner.error(error),
              OutlinedButton(onPressed: controller.reload, child: const Text('Try again')),
            ],
          ),
        ),
      );
    }

    if (controller.items.isEmpty) {
      return Center(child: Text(controller.loading ? 'Loading...' : emptyText));
    }

    return ListView.separated(
      itemCount: controller.items.length,
      separatorBuilder: (_, _) => const Divider(),
      itemBuilder: (context, index) {
        final item = controller.items[index];
        return Ink(
          color: isSelected?.call(item) ?? false ? AppColors.selection : null,
          child: InkWell(
            onTap: () => onOpen(item),
            child: Padding(
              padding: const EdgeInsets.symmetric(horizontal: AppSpacing.m, vertical: AppSpacing.xs),
              child: ConstrainedBox(
                constraints: const BoxConstraints(minHeight: AppSizes.buttonHeight),
                child: Row(
                  children: [
                    for (final column in columns)
                      Expanded(
                        flex: column.flex,
                        child: Padding(
                          padding: const EdgeInsets.only(right: AppSpacing.s),
                          child: column.cell(item),
                        ),
                      ),
                    SizedBox(
                      width: AppSizes.buttonHeight,
                      child: IconButton(
                        tooltip: 'Edit',
                        icon: const Icon(LucideIcons.pencil),
                        onPressed: () => onOpen(item),
                      ),
                    ),
                  ],
                ),
              ),
            ),
          ),
        );
      },
    );
  }

  Widget _buildPaging(BuildContext context) {
    return Padding(
      padding: const EdgeInsets.symmetric(horizontal: AppSpacing.m, vertical: AppSpacing.s),
      child: Row(
        children: [
          const Text('Rows per page'),
          const SizedBox(width: AppSpacing.s),
          DropdownButton<int>(
            value: controller.pageSize,
            underline: const SizedBox.shrink(),
            icon: const Icon(LucideIcons.chevronDown),
            style: Theme.of(context).textTheme.labelLarge,
            onChanged: (size) => controller.changePageSize(size!),
            items: [
              for (final size in PagedListController.pageSizes) DropdownMenuItem(value: size, child: Text('$size')),
            ],
          ),
          const SizedBox(width: AppSpacing.l),
          Text(controller.rangeText),
          const Spacer(),
          IconButton(
            tooltip: 'Previous page',
            icon: const Icon(LucideIcons.chevronLeft),
            onPressed: controller.hasPrevious && !controller.loading ? controller.previousPage : null,
          ),
          IconButton(
            tooltip: 'Next page',
            icon: const Icon(LucideIcons.chevronRight),
            onPressed: controller.hasNext && !controller.loading ? controller.nextPage : null,
          ),
        ],
      ),
    );
  }
}
