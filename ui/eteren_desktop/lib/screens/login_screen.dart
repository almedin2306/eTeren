import 'package:lucide_icons_flutter/lucide_icons.dart';
import 'package:material_ui/material_ui.dart';
import 'package:provider/provider.dart';

import '../core/app_theme.dart';
import '../core/form_submission.dart';
import '../core/validators.dart';
import '../providers/auth_provider.dart';
import '../widgets/app_logo.dart';
import '../widgets/app_text_field.dart';
import '../widgets/auth_card.dart';
import '../widgets/message_banner.dart';
import 'reset_password_screen.dart';

class LoginScreen extends StatefulWidget {
  const LoginScreen({super.key});

  @override
  State<LoginScreen> createState() => _LoginScreenState();
}

class _LoginScreenState extends State<LoginScreen> with FormSubmission {
  final _username = TextEditingController();
  final _password = TextEditingController();

  late String? _sessionMessage = context.read<AuthProvider>().sessionMessage;
  String? _successMessage;

  @override
  void dispose() {
    _username.dispose();
    _password.dispose();
    super.dispose();
  }

  Future<void> _login() {
    setState(() {
      _sessionMessage = null;
      _successMessage = null;
    });
    return submit(() => context.read<AuthProvider>().login(_username.text.trim(), _password.text));
  }

  Future<void> _openPasswordReset() async {
    final message = await Navigator.of(context)
        .push<String>(MaterialPageRoute(builder: (_) => const ResetPasswordScreen()));
    if (message == null || !mounted) {
      return;
    }

    _password.clear();
    showFormError(null);
    setState(() {
      _sessionMessage = null;
      _successMessage = message;
    });
  }

  @override
  Widget build(BuildContext context) {
    final textTheme = Theme.of(context).textTheme;

    return AuthCard(
      child: Form(
        key: formKey,
        onChanged: clearServerErrors,
        child: Column(
          mainAxisSize: MainAxisSize.min,
          crossAxisAlignment: CrossAxisAlignment.stretch,
          children: [
            const Align(alignment: Alignment.centerLeft, child: AppLogo()),
            const SizedBox(height: AppSpacing.l),
            Text('Log in', style: textTheme.headlineSmall),
            const SizedBox(height: AppSpacing.xs),
            Text('For administrators and researchers.', style: textTheme.bodyMedium),
            const SizedBox(height: AppSpacing.l),
            if (_successMessage case final message?) ...[
              MessageBanner.success(message),
              const SizedBox(height: AppSpacing.l),
            ],
            if (formError ?? _sessionMessage case final message?) ...[
              MessageBanner.error(message),
              const SizedBox(height: AppSpacing.l),
            ],
            AppTextField(
              label: 'Username *',
              controller: _username,
              icon: LucideIcons.user,
              autofocus: true,
              validator: (value) => Validators.required(value, 'Enter your username.') ?? serverError('username'),
            ),
            const SizedBox(height: AppSpacing.m),
            AppPasswordField(
              label: 'Password *',
              controller: _password,
              onSubmitted: _login,
              validator: (value) =>
                  (value == null || value.isEmpty ? 'Enter your password.' : null) ?? serverError('password'),
            ),
            const SizedBox(height: AppSpacing.s),
            Align(
              alignment: Alignment.centerRight,
              child: TextButton(
                onPressed: submitting ? null : _openPasswordReset,
                child: const Text('Forgot your password?'),
              ),
            ),
            const SizedBox(height: AppSpacing.s),
            FilledButton(onPressed: submitting ? null : _login, child: Text(submitting ? 'Logging in...' : 'Log in')),
          ],
        ),
      ),
    );
  }
}
