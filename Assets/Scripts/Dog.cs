using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Dog : Creature {
    public Dog() {
        name = "Dog";
        level_limit = 4;
    }

    public override void OnClick() {
        base.OnClick();
        Debug.Log("Bark!");
    }
    protected override void Reaction() {
        Debug.Log("Growth");
        Debug.Log("Jump");
    }
}
