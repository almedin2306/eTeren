import 'package:material_ui/material_ui.dart';

/// Makes a form read-only for the mouse and the keyboard while its values are being sent. If the form is still open
/// after the answer, the focus returns to the field in which the user was typing.
class FormLock extends StatefulWidget {
  const FormLock({required this.locked, required this.child, super.key});

  final bool locked;
  final Widget child;

  @override
  State<FormLock> createState() => _FormLockState();
}

class _FormLockState extends State<FormLock> {
  FocusNode? _focusBeforeLock;

  @override
  void didUpdateWidget(FormLock oldWidget) {
    super.didUpdateWidget(oldWidget);
    if (widget.locked && !oldWidget.locked) {
      _focusBeforeLock = FocusManager.instance.primaryFocus;
    } else if (!widget.locked && oldWidget.locked) {
      // The fields accept the focus again only after this frame.
      WidgetsBinding.instance.addPostFrameCallback((_) => _restoreFocus());
    }
  }

  void _restoreFocus() {
    final node = _focusBeforeLock;
    _focusBeforeLock = null;

    // A dialog that is just closing must not take the focus from the screen below it.
    if (mounted && node?.context != null && (ModalRoute.of(context)?.isCurrent ?? true)) {
      node!.requestFocus();
    }
  }

  @override
  Widget build(BuildContext context) => AbsorbPointer(
    absorbing: widget.locked,
    child: ExcludeFocus(excluding: widget.locked, child: widget.child),
  );
}
