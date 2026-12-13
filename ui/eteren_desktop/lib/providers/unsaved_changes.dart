import 'package:flutter/widgets.dart';

import '../widgets/app_dialog.dart';

/// Whether an open form has changes that are not saved. Shared by the form, its screen and the sidebar, so every way
/// of leaving the form asks the same question.
class UnsavedChanges {
  bool exist = false;

  /// Whether the form is sending or reading something now. It cannot be left until the answer arrives.
  bool saving = false;

  /// Returns true when nothing is being saved and nothing would be lost, or the user agrees to lose it.
  Future<bool> confirmLeaving(BuildContext context) async {
    if (saving) {
      showMessage(context, 'Please wait until the current action is finished.');
      return false;
    }
    if (!exist) {
      return true;
    }

    final confirmed = await confirmAction(
      context,
      title: 'Discard changes?',
      message: 'The changes in the open form are not saved.',
      confirmLabel: 'Discard',
    );
    if (confirmed) {
      exist = false;
    }
    return confirmed;
  }
}
