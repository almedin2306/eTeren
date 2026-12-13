import 'package:material_ui/material_ui.dart';

import 'api_exception.dart';

/// What every form does when it is sent: checks the fields, blocks a second click, and shows the server's messages
/// under the fields they belong to. The rest of the messages goes to [formError].
mixin FormSubmission<T extends StatefulWidget> on State<T> {
  final formKey = GlobalKey<FormState>();

  bool _submitting = false;
  String? _formError;
  Map<String, String> _serverErrors = const {};

  bool get submitting => _submitting;

  String? get formError => _formError;

  /// For validators: `Validators.email(value) ?? serverError('email')`.
  String? serverError(String field) => _serverErrors[field];

  /// For `Form.onChanged`: a message about the old value must not stay under a corrected one.
  void clearServerErrors() => _serverErrors = const {};

  void showFormError(String? message) => setState(() => _formError = message);

  /// Runs [action] if the fields are valid. Returns whether it succeeded.
  Future<bool> submit(Future<void> Function() action) async {
    clearServerErrors();
    return formKey.currentState!.validate() && await run(action);
  }

  /// Runs [action] without checking the fields.
  Future<bool> run(Future<void> Function() action) async {
    if (_submitting) {
      return false;
    }

    setState(() {
      _submitting = true;
      _formError = null;
    });

    try {
      await action();
      return true;
    } on ApiException catch (exception) {
      if (mounted) {
        _showServerErrors(exception);
      }
      return false;
    } finally {
      // The action may have replaced this screen, for example after a login.
      if (mounted) {
        setState(() => _submitting = false);
      }
    }
  }

  void _showServerErrors(ApiException exception) {
    _serverErrors = exception.fieldErrors;
    final shownUnderFields = exception.fieldErrors.isNotEmpty && !formKey.currentState!.validate();
    setState(
      () => _formError = shownUnderFields ? null : [exception.message, ...exception.fieldErrors.values].join('\n'),
    );
  }
}
