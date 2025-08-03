using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bunny : Creature {
    public Bunny() {
        name = "Bunny";
        level_limit = 4;
    }

    public override void OnClick() {
        base.OnClick();
        Debug.Log("Pur!");
    }

    protected override void Reaction() {
        Debug.Log("Growth");
        Debug.Log("Jump");
    }
}
