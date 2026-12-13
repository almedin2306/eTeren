import 'package:lucide_icons_flutter/lucide_icons.dart';
import 'package:material_ui/material_ui.dart';

import '../core/app_theme.dart';
import '../models/reference_item.dart';

/// A dropdown filled from a reference table. With an [emptyLabel] it also offers "no choice", for filters.
class ReferenceDropdown extends StatefulWidget {
  const ReferenceDropdown({
    required this.label,
    required this.options,
    required this.value,
    required this.onChanged,
    this.emptyLabel,
    this.helperText,
    this.validator,
    super.key,
  });

  final String label;
  final List<ReferenceItem> options;
  final int? value;
  final ValueChanged<int?>? onChanged;
  final String? emptyLabel;
  final String? helperText;
  final FormFieldValidator<int>? validator;

  @override
  State<ReferenceDropdown> createState() => _ReferenceDropdownState();
}

class _ReferenceDropdownState extends State<ReferenceDropdown> {
  final _field = GlobalKey<FormFieldState<int?>>();

  @override
  void didUpdateWidget(ReferenceDropdown oldWidget) {
    super.didUpdateWidget(oldWidget);

    // The value can also be set by another field: a genus sets its family. "Select a family." must then disappear.
    if (widget.value != oldWidget.value && (_field.currentState?.hasError ?? false)) {
      WidgetsBinding.instance.addPostFrameCallback((_) => _field.currentState?.validate());
    }
  }

  @override
  Widget build(BuildContext context) {
    return DropdownButtonFormField<int?>(
      key: _field,
      initialValue: widget.value,
      isExpanded: true,
      menuMaxHeight: AppSizes.menuMaxHeight,
      icon: const Icon(LucideIcons.chevronDown),
      style: Theme.of(context).textTheme.bodyLarge,
      autovalidateMode: AutovalidateMode.onUserInteractionIfError,
      decoration: InputDecoration(labelText: widget.label, helperText: widget.helperText, helperMaxLines: 2),
      validator: widget.validator,
      onChanged: widget.onChanged,
      items: [
        if (widget.emptyLabel case final text?) DropdownMenuItem(child: Text(text)),
        for (final option in widget.options)
          DropdownMenuItem(
            value: option.id,
            child: Text(option.name, overflow: TextOverflow.ellipsis),
          ),
      ],
    );
  }
}
