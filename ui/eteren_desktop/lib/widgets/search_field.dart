import 'package:flutter/services.dart';
import 'package:lucide_icons_flutter/lucide_icons.dart';
import 'package:material_ui/material_ui.dart';

/// The search above a list. It takes no more characters than the API allows.
class SearchField extends StatelessWidget {
  const SearchField({required this.controller, required this.hint, required this.onChanged, super.key});

  static const _maxLength = 100;

  final TextEditingController controller;
  final String hint;
  final ValueChanged<String> onChanged;

  @override
  Widget build(BuildContext context) => TextField(
    controller: controller,
    onChanged: onChanged,
    inputFormatters: [LengthLimitingTextInputFormatter(_maxLength)],
    decoration: InputDecoration(hintText: hint, prefixIcon: const Icon(LucideIcons.search)),
  );
}
