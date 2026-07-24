using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Levers : MonoBehaviour
{
    public int reqSum, sum;
    bool[] levers = new bool[10];
    [HideInInspector] public bool canMove = true;

    public void SetReqSum(string x)
    {
        sum = reqSum = 0;
        for (int i = 0; i < levers.Length; i++) levers[i] = false;
        int pot = 1;
        for(int i = x.Length - 1; i >= 0; i--)
        {
            reqSum += (x[i] - '0') * pot;
            pot *= 2;
        }
    }

    public void MoveLever(int l)
    {
        levers[l] = !levers[l];
        int x = 0;
        if (levers[l] == true) x = 1;
        else x = -1;
        sum += (int)Mathf.Pow(2, l) * x;
        if(sum == reqSum)
        {
            Quests.Instance.NextQuest();
            canMove = false;

        }
    }
}
