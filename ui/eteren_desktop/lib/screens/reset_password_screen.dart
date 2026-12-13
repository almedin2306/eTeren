import 'dart:async';

import 'package:lucide_icons_flutter/lucide_icons.dart';
import 'package:material_ui/material_ui.dart';
import 'package:provider/provider.dart';

import '../core/app_theme.dart';
import '../core/form_submission.dart';
import '../core/validators.dart';
import '../providers/auth_provider.dart';
import '../widgets/app_text_field.dart';
import '../widgets/auth_card.dart';
import '../widgets/message_banner.dart';

/// Two steps: the e-mail address to which the code is sent, then the code with the new password. Closes with the
/// server's message when the password is changed.
class ResetPasswordScreen extends StatefulWidget {
  const ResetPasswordScreen({super.key});

  @override
  State<ResetPasswordScreen> createState() => _ResetPasswordScreenState();
}

class _ResetPasswordScreenState extends State<ResetPasswordScreen> with FormSubmission {
  // The server sends at most one code a minute to the same address.
  static const _resendDelaySeconds = 60;

  final _email = TextEditingController();
  final _code = TextEditingController();
  final _newPassword = TextEditingController();
  final _confirmation = TextEditingController();

  /// The server's answer after a code was requested; null during the first step.
  String? _codeSentMessage;

  Timer? _resendTimer;
  int _secondsToResend = 0;

  @override
  void dispose() {
    _resendTimer?.cancel();
    _email.dispose();
    _code.dispose();
    _newPassword.dispose();
    _confirmation.dispose();
    super.dispose();
  }

  Future<void> _requestCode() async {
    final message = await context.read<AuthProvider>().requestPasswordReset(_email.text.trim());
    if (mounted) {
      setState(() => _codeSentMessage = message);
      _startResendCountdown();
    }
  }

  void _startResendCountdown() {
    _resendTimer?.cancel();
    _secondsToResend = _resendDelaySeconds;
    _resendTimer = Timer.periodic(const Duration(seconds: 1), (timer) {
      setState(() => _secondsToResend--);
      if (_secondsToResend == 0) {
        timer.cancel();
      }
    });
  }

  Future<void> _changePassword() async {
    String? message;
    final changed = await submit(() async {
      message = await context.read<AuthProvider>().resetPassword(
        email: _email.text.trim(),
        code: _code.text.trim(),
        newPassword: _newPassword.text,
        confirmation: _confirmation.text,
      );
    });
    if (changed && mounted) {
      Navigator.of(context).pop(message);
    }
  }

  void _back() {
    if (_codeSentMessage == null) {
      Navigator.of(context).pop();
      return;
    }

    _resendTimer?.cancel();
    showFormError(null);
    setState(() => _codeSentMessage = null);
  }

  @override
  Widget build(BuildContext context) {
    final codeSentMessage = _codeSentMessage;

    return AuthCard(
      child: Form(
        key: formKey,
        onChanged: clearServerErrors,
        child: Column(
          // A new key for each step, so the fields of the second step do not take over the state of the first.
          key: ValueKey(codeSentMessage == null),
          mainAxisSize: MainAxisSize.min,
          crossAxisAlignment: CrossAxisAlignment.stretch,
          children: [
            Align(
              alignment: Alignment.centerLeft,
              child: TextButton.icon(
                onPressed: submitting ? null : _back,
                icon: const Icon(LucideIcons.arrowLeft),
                label: const Text('Back'),
              ),
            ),
            const SizedBox(height: AppSpacing.m),
            Text('Reset password', style: Theme.of(context).textTheme.headlineSmall),
            const SizedBox(height: AppSpacing.m),
            if (formError case final message?) ...[MessageBanner.error(message), const SizedBox(height: AppSpacing.m)],
            if (codeSentMessage == null) ..._emailStep() else ..._passwordStep(codeSentMessage),
          ],
        ),
      ),
    );
  }

  List<Widget> _emailStep() => [
    const Text('Enter the e-mail address of your account. We will send you a code for a new password.'),
    const SizedBox(height: AppSpacing.l),
    AppTextField(
      label: 'E-mail *',
      controller: _email,
      icon: LucideIcons.mail,
      autofocus: true,
      onSubmitted: () => submit(_requestCode),
      validator: (value) => Validators.email(value) ?? serverError('email'),
    ),
    const SizedBox(height: AppSpacing.l),
    FilledButton(
      onPressed: submitting ? null : () => submit(_requestCode),
      child: Text(submitting ? 'Sending...' : 'Send code'),
    ),
  ];

  List<Widget> _passwordStep(String codeSentMessage) => [
    MessageBanner.success(codeSentMessage),
    const SizedBox(height: AppSpacing.l),
    AppTextField(
      label: 'Code *',
      controller: _code,
      icon: LucideIcons.keyRound,
      autofocus: true,
      validator: (value) => Validators.resetCode(value) ?? serverError('code'),
    ),
    const SizedBox(height: AppSpacing.m),
    AppPasswordField(
      label: 'New password *',
      controller: _newPassword,
      helperText: '8 to 50 characters, at least one letter and one digit',
      validator: (value) => Validators.newPassword(value) ?? serverError('newPassword'),
    ),
    const SizedBox(height: AppSpacing.m),
    AppPasswordField(
      label: 'Confirm new password *',
      controller: _confirmation,
      onSubmitted: _changePassword,
      validator: (value) =>
          Validators.passwordConfirmation(value, _newPassword.text) ?? serverError('newPasswordConfirmation'),
    ),
    const SizedBox(height: AppSpacing.l),
    FilledButton(
      onPressed: submitting ? null : _changePassword,
      child: Text(submitting ? 'Please wait...' : 'Change password'),
    ),
    const SizedBox(height: AppSpacing.s),
    TextButton(
      onPressed: submitting || _secondsToResend > 0 ? null : () => run(_requestCode),
      child: Text(_secondsToResend > 0 ? 'You can request a new code in $_secondsToResend s' : 'Send a new code'),
    ),
  ];
}
