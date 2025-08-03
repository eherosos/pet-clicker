using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Cat : Creature {
    public Cat() {
        name = "Cat";
        level_limit = 3;
    }

    public override void OnClick() {
        base.OnClick();
        Debug.Log("Meow!");
    }
    protected override void Reaction() {
        Debug.Log("Growth");
        Debug.Log("Flip");
    }
}
