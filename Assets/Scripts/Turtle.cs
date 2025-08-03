using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Turtle : Creature {
    public Turtle() {
        name = "Turtle";
        level_limit = 3;
    }

    public override void OnClick() {
        base.OnClick();
        Debug.Log("Brrr");
    }

    protected override void Reaction() {
        Debug.Log("Growth");
        Debug.Log("Sleep");
    }
}
