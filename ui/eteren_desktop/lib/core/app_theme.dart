import 'package:material_ui/material_ui.dart';

/// Every colour of the application, taken from the mockups.
abstract final class AppColors {
  static const primary = Color(0xFF2E7D4F);
  static const darkGreen = Color(0xFF1F5C3A);
  static const primaryContainer = Color(0xFFB9ECC9);
  static const background = Color(0xFFF7FAF6);
  static const sidebar = Color(0xFFEFF5EF);
  static const selection = Color(0xFFD3E8D9);
  static const card = Color(0xFFFFFFFF);
  static const text = Color(0xFF181D19);
  static const secondaryText = Color(0xFF414942);
  static const border = Color(0xFFC9D1C7);
  static const error = Color(0xFFB3261E);
  static const errorContainer = Color(0xFFF9DEDC);
  static const success = Color(0xFF1D6A3F);
  static const successContainer = Color(0xFFD0EDD9);
  static const warning = Color(0xFF8A5300);
  static const warningContainer = Color(0xFFFCEBCB);
  static const star = Color(0xFFF2C94C);
}

abstract final class AppSpacing {
  static const xs = 4.0;
  static const s = 8.0;
  static const m = 16.0;
  static const l = 24.0;
  static const xl = 32.0;
}

abstract final class AppSizes {
  static const sidebarWidth = 280.0;
  static const loginCardWidth = 420.0;
  static const dialogWidth = 520.0;
  static const menuMaxHeight = 360.0;
  static const mapDialogWidth = 880.0;
  static const mapPreviewHeight = 180.0;
  static const mapPickerHeight = 460.0;
  static const tableListWidth = 220.0;
  static const headerHeight = 80.0;
  static const icon = 20.0;
  static const smallIcon = 14.0;
  static const listImage = 44.0;
  static const thumbnail = 96.0;
  static const uploadWidth = 160.0;
  static const sidePanelWidth = 440.0;
  static const buttonHeight = 48.0;
  static const controlRadius = 8.0;
  static const cardRadius = 16.0;
}

abstract final class AppTheme {
  static final light = ThemeData(
    colorScheme: const ColorScheme.light(
      primary: AppColors.primary,
      onPrimary: AppColors.card,
      primaryContainer: AppColors.primaryContainer,
      onPrimaryContainer: AppColors.darkGreen,
      secondary: AppColors.darkGreen,
      onSecondary: AppColors.card,
      secondaryContainer: AppColors.selection,
      onSecondaryContainer: AppColors.text,
      surface: AppColors.card,
      onSurface: AppColors.text,
      onSurfaceVariant: AppColors.secondaryText,
      outline: AppColors.secondaryText,
      outlineVariant: AppColors.border,
      error: AppColors.error,
      errorContainer: AppColors.errorContainer,
      onErrorContainer: AppColors.error,
    ),
    fontFamily: 'Inter',
    scaffoldBackgroundColor: AppColors.background,
    textTheme: const TextTheme(
      headlineSmall: TextStyle(fontSize: 24, fontWeight: FontWeight.w700),
      titleLarge: TextStyle(fontSize: 20, fontWeight: FontWeight.w700),
      titleMedium: TextStyle(fontSize: 16, fontWeight: FontWeight.w600),
      bodyLarge: TextStyle(fontSize: 16),
      bodyMedium: TextStyle(fontSize: 14),
      bodySmall: TextStyle(fontSize: 13),
      labelLarge: TextStyle(fontSize: 14, fontWeight: FontWeight.w600),
    ).apply(bodyColor: AppColors.text, displayColor: AppColors.text),
    dividerTheme: const DividerThemeData(color: AppColors.border, thickness: 1, space: 1),
    iconTheme: const IconThemeData(color: AppColors.secondaryText, size: AppSizes.icon),
    cardTheme: CardThemeData(
      color: AppColors.card,
      elevation: 0,
      margin: EdgeInsets.zero,
      shape: RoundedRectangleBorder(
        side: const BorderSide(color: AppColors.border),
        borderRadius: BorderRadius.circular(AppSizes.cardRadius),
      ),
    ),
    inputDecorationTheme: InputDecorationThemeData(
      border: OutlineInputBorder(borderRadius: BorderRadius.circular(AppSizes.controlRadius)),
      errorMaxLines: 3,
    ),
    listTileTheme: const ListTileThemeData(
      dense: true,
      shape: StadiumBorder(),
      selectedTileColor: AppColors.selection,
      selectedColor: AppColors.text,
      iconColor: AppColors.secondaryText,
      horizontalTitleGap: AppSpacing.m,
    ),
    snackBarTheme: const SnackBarThemeData(behavior: SnackBarBehavior.floating, width: AppSizes.dialogWidth),
    filledButtonTheme: FilledButtonThemeData(
      style: FilledButton.styleFrom(
        minimumSize: const Size(0, AppSizes.buttonHeight),
        padding: const EdgeInsets.symmetric(horizontal: AppSpacing.l),
      ),
    ),
  );
}
