using Godot;
using System;
using Array = Godot.Collections.Array;

public enum AnimationType
{
    Idle,
    Walk,
    Jump,
    Dash,
    Atk,
    Skill,
    Hurt,
    Die,
}

public partial class CharacterAnimated : AnimatedSprite2D
{
    public override void _Ready()
    {
        base._Ready();
        PlayRandom();
    }

    public void PlayRandom()
    {
        string[] animationNames = GetSpriteFrames().GetAnimationNames();
        Play(animationNames[GD.RandRange(0, animationNames.Length - 1)]);
    }
    
}