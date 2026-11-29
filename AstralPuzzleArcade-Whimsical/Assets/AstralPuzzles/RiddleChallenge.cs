using System.Collections.Generic;
using UnityEngine;
namespace AstralPuzzles {

public static class RiddleChallenge {

    public struct Riddle {
        public string question;
        public string answer;
        public string[] hints;
        public string sprite;
    }
    public static readonly Riddle[] Riddles = {
        new Riddle {
            question  = "I have cities, but no houses live there. I have mountains, but no trees grow. I have water, but no fish swim. I have roads, but no cars travel. What am I?",
            answer    = "map",
            hints     = new[]{"I am flat and made by human hands.", "Explorers carry me on journeys.", "I show the world in miniature."},
            sprite    = "star"
        },
        new Riddle {
            question  = "The more you take, the more you leave behind. What am I?",
            answer    = "footsteps",
            hints     = new[]{"Think of what happens when you walk.", "They are marks left on soft ground.", "You cannot take them with you, yet you make more with every step."},
            sprite    = "wind"
        },
        new Riddle {
            question  = "I speak without a mouth and hear without ears. I have no body, but I come alive with wind. What am I?",
            answer    = "echo",
            hints     = new[]{"I repeat what you say.", "Shout in a canyon and you will find me.", "I am your voice bounced back to you."},
            sprite    = "water"
        }
    };

    public static int   riddleIndex;
    public static int   hintIndex;
    public static bool  solved;
    public static bool  currentSolved;
    public static string inputText  = "";
    public static string feedback   = "";
    public static string hintText   = "";
    public static bool  showHint;

    public static void Reset() {
        riddleIndex   = 0;
        hintIndex     = 0;
        solved        = false;
        currentSolved = false;
        inputText     = "";
        feedback      = "Type your answer and press enter or the check button.";
        hintText      = "";
        showHint      = false;
    }

    public static void NextRiddle() {
        riddleIndex++;
        hintIndex     = 0;
        currentSolved = false;
        inputText     = "";
        hintText      = "";
        showHint      = false;
        if(riddleIndex >= Riddles.Length) solved = true;
        else feedback = "Riddle " + (riddleIndex+1) + " of 3. What could it be?";
    }

    public static bool TryAnswer() {
        if(solved || currentSolved || riddleIndex >= Riddles.Length) return false;
        string guess = inputText.Trim().ToLowerInvariant();
        if(string.IsNullOrEmpty(guess)) return false;
        if(guess == Riddles[riddleIndex].answer) {
            currentSolved = true;
            feedback      = "Brilliant! The ancient seal glows.";
            showHint      = false;
            return true;
        }
        feedback  = "Not quite. Listen again to the riddle.";
        inputText = "";
        return false;
    }

    public static void RequestHint() {
        if(riddleIndex >= Riddles.Length) return;
        string[] hints = Riddles[riddleIndex].hints;
        if(hintIndex < hints.Length) {
            hintText  = hints[hintIndex];
            showHint  = true;
            feedback  = "The astral guide whispers a clue...";
            hintIndex++;
        } else {
            hintText = "The guide has shared all their secrets. Think carefully!";
            showHint  = true;
        }
    }
    static GUIStyle labelStyle, buttonStyle, inputStyle;

    public static void Text(Rect rect,string text,int size=20,bool bold=false,bool dark=false) {
        if(labelStyle==null) labelStyle=new GUIStyle(GUI.skin.label);
        labelStyle.fontSize=size;
        labelStyle.fontStyle=bold?FontStyle.Bold:FontStyle.Normal;
        labelStyle.wordWrap=true;
        labelStyle.alignment=TextAnchor.UpperLeft;
        labelStyle.normal.textColor=dark?GardenPixels.Ink:GardenPixels.Cream;
        GUI.Label(rect,text,labelStyle);
    }

    public static bool Button(Rect rect,string text) {
        if(buttonStyle==null) {
            buttonStyle=new GUIStyle(GUI.skin.button);
            buttonStyle.fontSize=20;
            buttonStyle.fontStyle=FontStyle.Bold;
        }
        return GUI.Button(rect,text,buttonStyle);
    }

    public static string Input(Rect rect,string value) {
        if(inputStyle==null) {
            inputStyle=new GUIStyle(GUI.skin.textField);
            inputStyle.fontSize=24;
            inputStyle.alignment=TextAnchor.MiddleLeft;
            inputStyle.padding=new RectOffset(12,12,8,8);
            foreach(var state in new[]{inputStyle.normal,inputStyle.hover,inputStyle.active,inputStyle.focused}) {
                state.background=Texture2D.whiteTexture;
                state.textColor=GardenPixels.Ink;
            }
        }
        return GUI.TextField(rect,value,32,inputStyle);
    }

}
}
