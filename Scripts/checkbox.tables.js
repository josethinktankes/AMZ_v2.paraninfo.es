function ChangeCheckBoxState(id, checkstate) {
    var chb = document.getElementById(id);
    if (chb != null)
        chb.checked = checkstate;
}

//The method "ChangeCheckBoxState" will simply change the state of a Checkbox control to the value specified in the parameter checkstate.

function ChangeAllCheckBoxStates(checkstate) {
    if (CheckBoxIDs != null) {
        for (var i = 0; i < CheckBoxIDs.length; i++)
            ChangeCheckBoxState(CheckBoxIDs[i], checkstate);
    }
}

//The method "ChangeAllCheckBoxStates" will set all checkboxes in the CheckBoxIDs arrayd variable to the value specified in the checkstate parameter.

function ChangeHeaderState() {
    if (CheckBoxIDs != null) {
        for (var i = 1; i < CheckBoxIDs.length; i++) {
            var chb = document.getElementById(CheckBoxIDs[i]);
            if (!chb.checked) {
                ChangeCheckBoxState(CheckBoxIDs[0], false);
                return;
            }
        }
        ChangeCheckBoxState(CheckBoxIDs[0], true);
    }
}