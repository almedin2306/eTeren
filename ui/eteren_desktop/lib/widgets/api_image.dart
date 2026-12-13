import 'package:cached_network_image/cached_network_image.dart';
import 'package:lucide_icons_flutter/lucide_icons.dart';
import 'package:material_ui/material_ui.dart';
import 'package:provider/provider.dart';

import '../core/app_theme.dart';
import '../services/image_cache.dart';

/// A square image from the API, or an icon when there is none.
class ApiImage extends StatelessWidget {
  const ApiImage({required this.path, required this.size, super.key});

  final String? path;
  final double size;

  @override
  Widget build(BuildContext context) {
    final path = this.path;

    return ClipRRect(
      borderRadius: BorderRadius.circular(AppSizes.controlRadius),
      child: SizedBox.square(
        dimension: size,
        child: path == null
            ? const _Placeholder(LucideIcons.image)
            : CachedNetworkImage(
                imageUrl: path,
                cacheManager: context.read<ApiImageCache>(),
                fit: BoxFit.cover,
                // A photo of 10 MB is decoded only as large as it is shown.
                memCacheWidth: (size * MediaQuery.devicePixelRatioOf(context) * 2).round(),
                placeholder: (_, _) => const ColoredBox(color: AppColors.sidebar),
                errorWidget: (_, _, _) => const _Placeholder(LucideIcons.imageOff),
              ),
      ),
    );
  }
}

class _Placeholder extends StatelessWidget {
  const _Placeholder(this.icon);

  final IconData icon;

  @override
  Widget build(BuildContext context) => ColoredBox(
    color: AppColors.sidebar,
    child: Icon(icon, color: AppColors.secondaryText),
  );
}
