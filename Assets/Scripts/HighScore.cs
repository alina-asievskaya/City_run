using System.Collections;
using System.Collections.Generic;
using System.Data;
using System;
using UnityEngine;
class HighScore
{
    public int Score { get; private set; }
    public string Name { get; private set; }
    public int ID { get; private set; }
    public HighScore(int ID, string name, int score)
    {

        this.ID = ID;
        this.Name = name;
        this.Score = score;

    }
}
