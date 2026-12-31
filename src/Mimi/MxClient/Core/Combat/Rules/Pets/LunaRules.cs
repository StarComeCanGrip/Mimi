using System;
using System.Linq;

namespace MxClient.Core.Combat;

internal static class LunaRules
{
    internal static int Negative(SpiritState pet) => pet.Stages.Take(7).Count(n=>n<0);
    internal static int NewMoonOpening(int fallen) => 100+30*fallen;
    internal static int NewMoonDrain(int maxHp,int items) => items>0?maxHp*(10+5*items)/100:0;
    internal static int Threshold(int items) => Math.Min(450,150+50*items);
    internal static bool Finishes(int hp,int items) => hp>0 && hp<Threshold(items);
    internal static int Strength(int cleansed) => 115+(cleansed>=3?30*cleansed:0);
    internal static int HalfMoonSplash(int negatives) => negatives<3 ? 50+25*negatives : 0;
    internal static int Delete(int maximum) => (maximum+1)/2;
    internal static int Heal(int hp,bool moon) => hp*(moon?5:8)/10;
    internal static int BaseAttack(SpiritState pet,int panel,GuardianPetStats? guardian) =>
        Math.Max(0,panel-PrisonFlameEstimate.Equipment(pet,1)-(guardian?.Attack??0));
    internal static int Sacrifice(int attack,int stage,double roll) =>
        attack*6/10+70*Math.Max(0,stage)+55+(int)Math.Round(25*roll,MidpointRounding.AwayFromZero);
    internal static int Splash(int fixedHit) => fixedHit*35/100;
    internal static bool ProtectedFrom(CombatSpirit? attacker) => attacker?.Features.Any(t=>t is 7 or 12)==true;
}
