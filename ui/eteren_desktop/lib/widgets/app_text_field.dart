import 'package:lucide_icons_flutter/lucide_icons.dart';
import 'package:material_ui/material_ui.dart';

/// Text field of every form. An error appears when the form is sent and disappears as soon as the value is corrected.
class AppTextField extends StatelessWidget {
  const AppTextField({
    required this.label,
    required this.controller,
    this.validator,
    this.icon,
    this.autofocus = false,
    this.onSubmitted,
    this.maxLines = 1,
    this.style,
    super.key,
  });

  final String label;
  final TextEditingController controller;
  final int maxLines;
  final TextStyle? style;
  final FormFieldValidator<String>? validator;
  final IconData? icon;
  final bool autofocus;
  final VoidCallback? onSubmitted;

  @override
  Widget build(BuildContext context) {
    return TextFormField(
      controller: controller,
      autofocus: autofocus,
      autovalidateMode: AutovalidateMode.onUserInteractionIfError,
      validator: validator,
      maxLines: maxLines,
      style: style,
      textInputAction: switch (onSubmitted) {
        _ when maxLines > 1 => TextInputAction.newline,
        null => TextInputAction.next,
        _ => TextInputAction.done,
      },
      // Without this Enter takes the focus from the field, also when the form is then refused.
      onEditingComplete: onSubmitted == null ? null : () {},
      onFieldSubmitted: onSubmitted == null ? null : (_) => onSubmitted!(),
      decoration: InputDecoration(
        labelText: label,
        alignLabelWithHint: maxLines > 1,
        prefixIcon: icon == null ? null : Icon(icon),
      ),
    );
  }
}

class AppPasswordField extends StatefulWidget {
  const AppPasswordField({
    required this.label,
    required this.controller,
    required this.validator,
    this.helperText,
    this.onSubmitted,
    super.key,
  });

  final String label;
  final TextEditingController controller;
  final FormFieldValidator<String> validator;
  final String? helperText;
  final VoidCallback? onSubmitted;

  @override
  State<AppPasswordField> createState() => _AppPasswordFieldState();
}

class _AppPasswordFieldState extends State<AppPasswordField> {
  bool _visible = false;

  @override
  Widget build(BuildContext context) {
    final onSubmitted = widget.onSubmitted;

    return TextFormField(
      controller: widget.controller,
      obscureText: !_visible,
      autovalidateMode: AutovalidateMode.onUserInteractionIfError,
      validator: widget.validator,
      textInputAction: onSubmitted == null ? TextInputAction.next : TextInputAction.done,
      // Without this Enter takes the focus from the field, also when the form is then refused.
      onEditingComplete: onSubmitted == null ? null : () {},
      onFieldSubmitted: onSubmitted == null ? null : (_) => onSubmitted(),
      decoration: InputDecoration(
        labelText: widget.label,
        helperText: widget.helperText,
        helperMaxLines: 2,
        prefixIcon: const Icon(LucideIcons.lock),
        suffixIcon: IconButton(
          tooltip: _visible ? 'Hide password' : 'Show password',
          icon: Icon(_visible ? LucideIcons.eyeOff : LucideIcons.eye),
          onPressed: () => setState(() => _visible = !_visible),
        ),
      ),
    );
  }
}
