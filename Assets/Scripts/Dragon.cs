using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Dragon : Creature {
    public Dragon() {
        name = "Dragon";
        level_limit = 5;
    }

    public override void OnClick() {
        base.OnClick();
        Debug.Log("Ohhh");
    }
}
