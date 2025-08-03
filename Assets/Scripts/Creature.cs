using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class Creature {
    public string name;
    protected int happiness = 0;
    protected int level_limit = 3;
    public virtual int Happiness {
        get { return happiness; }
        protected set {
            happiness = value;
            if (happiness % level_limit == 0 && happiness != 0) {
                LevelUp();
            }
        }
    }
    protected int level = 1;
    public virtual void OnClick() {
        Happiness++;
        Debug.Log("Happiness++");
    }

    protected virtual void LevelUp() {
        level++;
        //happiness = 0;
        Reaction();
    }

    protected virtual void Reaction() {
        Debug.Log("Sleep");
    }
}
