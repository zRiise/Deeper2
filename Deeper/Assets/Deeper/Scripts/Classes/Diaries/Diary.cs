using System;
using UnityEngine;

[Serializable]
[CreateAssetMenu(fileName = "New Diary", menuName = "StoryTelling System/Diary")]
public class Diary : ScriptableObject
{
    [SerializeField] [TextArea(100,150)] private string text;

    public string GetText()
    {
        return text;
    }
}
