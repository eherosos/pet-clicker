using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager instance { get; private set; }

    private List<Creature> creatures = new List<Creature>();
    private int mIndex = 0;

    private void Awake() {
        instance = this;
        creatures.Add(new Bunny());
        creatures.Add(new Turtle());
        creatures.Add(new Dragon());
        creatures.Add(new Dog());
        creatures.Add(new Cat());
    }

    private void Start() {
        UIManager.onClick = ClikeAtCreature;
        UIManager.onSelectCreature = SelectCreature;
        UIManager.onUpdateStatus(GetCurrentCreature());
        //UIManager.instance.ShowCurrentCreature(creatures[mIndex]);
    }

    private Creature GetCurrentCreature() {
        if (mIndex >= creatures.Count) mIndex = 0;
        else if (mIndex < 0) mIndex = creatures.Count - 1;
        return creatures[mIndex];
    }

    private void ClikeAtCreature() {
        var creature = GetCurrentCreature();
        creature.OnClick();
        UIManager.onUpdateStatus(creature);
    }

    private void SelectCreature(bool right) {
        mIndex = (right) ? mIndex + 1 : mIndex - 1;
        UIManager.onUpdateStatus(GetCurrentCreature());
    }
}
