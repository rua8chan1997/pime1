using UnityEngine;
using System;
using System.Collections.Generic;
[CreateAssetMenu(fileName = "Bubble Info SO", menuName = "Hole/Scriptable Object/Bubble Info")]
public class BubbleRewardInfo : ScriptableObject
{
    public BubbleInfo topLeftInfo;
    public BubbleInfo topRightInfo;
    public BubbleInfo bottomLeftInfo;
    public BubbleInfo bottomRightInfo;
}
[Serializable]
public class BubbleInfo
{
    public Sprite handleSprite;
    public Vector2 handleAnchorPosition;
    public Vector2 contentAnchorPosition;
    public Vector2 contentPivot;
}
[Serializable]
public class BubbleRewardData
{
    public BubbleTextInfo textInfo;

    public BubbleRewardData(BubbleTextInfo textInfo)
    {
        this.textInfo = textInfo;
    }
}
[Serializable]
public class BubbleTextInfo
{
    public string text;
    public Vector2 sizeDelta;
    public BubbleTextPosition textPosition;

    public BubbleTextInfo()
    {
        
    }
    
    public BubbleTextInfo(string text, Vector2 sizeDelta, BubbleTextPosition textPosition)
    {
        this.text = text;  
        this.sizeDelta = sizeDelta;
        this.textPosition = textPosition;
    }
}
public enum BubbleTextPosition
{
    Top,
    Bottom,
    Left,
    Right,
}