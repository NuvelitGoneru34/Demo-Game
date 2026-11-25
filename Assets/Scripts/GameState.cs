using UnityEngine;

public enum Basis { TitForTat, Friedman, Joss }

public static class GameState
{
    public static Basis Basis = Basis.TitForTat;
    public static bool BasisChosen;

    public static int MemEpisodic = 82;
    public static int MemSemantic = 98;
    public static int MemProcedural = 95;
    public static int MemEmotional = 78;
    public static int MemAutobio = 81;

    public static int ShootingScore = -1;
    public static int LogicScore = -1;
    public static bool ShootingDone;
    public static bool LogicDone;
    public static int ShootingMaxScore;
    public static int LogicMaxScore = 10;

    public static bool TalkedToNpc;
    public static int RoomsVisited;
    public static int TotalRooms = 3;

    public static string BasisName => Basis switch
    {
        Basis.TitForTat => "Око за око",
        Basis.Friedman => "Фридман",
        _ => "Джосс"
    };
}