using System.Collections.Generic;
using UnityEngine;

// TEMPORAIRE (outil de construction + robot de test, supprimé une fois les segments validés).
// Plans des segments : repère local du segment, x = travers (0 = milieu de la piste, ±6 = bords),
// y = hauteur au-dessus de la piste de départ, z = distance depuis le début du segment.
public class SegmentDesign
{
    public enum Kind { Track, Ramp, Spike, Coin, Malus, Gem, Accelerator, TrapSideways, TrapForward, CanonLeft, CanonRight, WallLeft, WallRight, Teleporter }

    public struct Piece
    {
        public Kind kind;
        public Vector3 a;     // position (ou début pour Track/Ramp)
        public Vector3 b;     // fin pour Track/Ramp, destination pour Teleporter
        public float p1, p2;  // largeur/angle/distance/vitesse selon le type
    }

    public string name;
    public int difficulty;
    public Vector3 end;
    public readonly List<Piece> pieces = new List<Piece>();
    public readonly List<Vector2> path = new List<Vector2>();   // (z, x) chemin prévu pour le robot
    public readonly List<float> jumps = new List<float>();      // z où le robot saute

    public SegmentDesign(string name, int difficulty) { this.name = name; this.difficulty = difficulty; }

    SegmentDesign Add(Kind k, Vector3 a, Vector3 b = default, float p1 = 0, float p2 = 0) { pieces.Add(new Piece { kind = k, a = a, b = b, p1 = p1, p2 = p2 }); return this; }

    public SegmentDesign Track(float z0, float z1, float x = 0, float y = 0, float width = 1) => Add(Kind.Track, new Vector3(x, y, z0), new Vector3(x, y, z1), width);
    public SegmentDesign Ramp(float z0, float length, float angle, float x = 0, float y = 0) => Add(Kind.Ramp, new Vector3(x, y, z0), new Vector3(x, y, z0 + length), angle);
    public SegmentDesign Spike(float x, float z, float y = 0) => Add(Kind.Spike, new Vector3(x, y, z));
    public SegmentDesign Coin(float x, float z, float y = 0) => Add(Kind.Coin, new Vector3(x, y, z));
    public SegmentDesign Coins(float x, float z0, float z1, float y = 0, float step = 7) { for (float z = z0; z <= z1 + 0.01f; z += step) Coin(x, z, y); return this; }
    public SegmentDesign Malus(float x, float z, float y = 0) => Add(Kind.Malus, new Vector3(x, y, z));
    public SegmentDesign Gem(float x, float z, float y = 0) => Add(Kind.Gem, new Vector3(x, y, z));
    public SegmentDesign GemRow(float z, float y = 0) => Gem(-4, z, y).Gem(0, z, y).Gem(4, z, y);
    public SegmentDesign Accelerator(float z, float x = 0, float y = 0) => Add(Kind.Accelerator, new Vector3(x, y, z));
    public SegmentDesign TrapSideways(float x, float z, float width, float distance, float speed = 2, float y = 0) => Add(Kind.TrapSideways, new Vector3(x, y, z), new Vector3(width, 0, 0), distance, speed);
    public SegmentDesign TrapForward(float x, float z, float width, float y = 0) => Add(Kind.TrapForward, new Vector3(x, y, z), default, width);
    public SegmentDesign CanonLeft(float z, float y = 0) => Add(Kind.CanonLeft, new Vector3(-11, y, z));
    public SegmentDesign CanonRight(float z, float y = 0) => Add(Kind.CanonRight, new Vector3(11, y, z));
    public SegmentDesign WallLeft(float z, float y = 0) => Add(Kind.WallLeft, new Vector3(0, y, z));
    public SegmentDesign WallRight(float z, float y = 0) => Add(Kind.WallRight, new Vector3(0, y, z));
    public SegmentDesign Teleporter(float x, float z, Vector3 destination, float y = 0) => Add(Kind.Teleporter, new Vector3(x, y, z), destination);
    public SegmentDesign End(float x, float y, float z) { end = new Vector3(x, y, z); return this; }
    public SegmentDesign Path(params float[] zx) { for (int i = 0; i < zx.Length; i += 2) path.Add(new Vector2(zx[i], zx[i + 1])); return this; }
    public SegmentDesign Jump(params float[] z) { jumps.AddRange(z); return this; }

    // Largeur d'un groupe de pics : ~4.9 m. Couloirs : gauche -4, milieu 0, droite 4.
    public static List<SegmentDesign> All()
    {
        var list = new List<SegmentDesign>();

        // Départ : ligne droite calme avec des pièces.
        list.Add(new SegmentDesign("Depart", 0)
            .Track(0, 160).Coins(0, 40, 150, 0, 10)
            .End(0, 0, 160).Path(0, 0, 160, 0));

        // 1 - Slalom : un groupe de pics à la fois, il suffit de changer de couloir.
        list.Add(new SegmentDesign("01_Slalom", 1)
            .Track(0, 170)
            .Spike(-4, 30).Spike(4, 60).Spike(0, 95).Spike(-4.5f, 135).Spike(4.5f, 135)
            .Coins(0, 15, 50).Coins(0, 65, 75, 0, 5).Coins(-4, 85, 105, 0, 5).Coins(0, 120, 160)
            .Malus(4, 30).Malus(-4, 60).Malus(4, 95)
            .End(0, 0, 170).Path(0, 0, 72, 0, 82, -4, 108, -4, 118, 0, 170, 0));

        // 2 - Petit saut : une rampe pour passer un trou, sans accélérateur.
        list.Add(new SegmentDesign("02_PetitSaut", 1)
            .Track(0, 70).Ramp(70, 20, 12).Track(104, 190)
            .Coins(0, 20, 60).Coin(0, 93, 6).Coin(0, 99, 5).Coins(0, 115, 180)
            .Spike(-4, 150).Malus(-4, 125)
            .End(0, 0, 190).Path(0, 0, 190, 0));

        // 3 - Saute-pics : des gemmes de saut puis des rangées de pics sur toute la largeur.
        list.Add(new SegmentDesign("03_SautePics", 1)
            .Track(0, 180)
            .GemRow(30).Spike(-4.5f, 75).Spike(0, 75).Spike(4.5f, 75)
            .GemRow(105).Spike(-4.5f, 145).Spike(0, 145).Spike(4.5f, 145)
            .Coins(0, 10, 55).Coin(0, 75, 5).Coins(0, 90, 125).Coin(0, 145, 5).Coins(0, 160, 175)
            .End(0, 0, 180).Path(0, 0, 180, 0).Jump(62, 132));

        // 4 - Téléporteur : la piste s'arrête, le portail envoie sur une piste parallèle.
        list.Add(new SegmentDesign("04_Teleporteur", 1)
            .Track(0, 95).Spike(4, 45).Spike(-4, 70)
            .Teleporter(0, 88, new Vector3(25, 1, 112))
            .Track(108, 200, 25)
            .Coins(0, 15, 35).Coins(0, 50, 80, 0, 6).Coins(25, 120, 150).Coins(29, 158, 178, 0, 5).Malus(21, 150).Spike(21, 165)
            .End(25, 0, 200).Path(0, 0, 80, 0, 105, 25, 150, 25, 156, 29, 176, 29, 184, 25, 200, 25));

        // 5 - Couloir piégé : murs qui glissent de gauche à droite, puis un mur qui fonce.
        list.Add(new SegmentDesign("05_CouloirPiege", 2)
            .Track(0, 210)
            .TrapSideways(-2.5f, 50, 4.3f, 2.5f).TrapSideways(2.5f, 100, 4.3f, 2.5f)
            .Spike(4, 130).TrapForward(-3, 185, 6)
            .Coins(4, 30, 70).Coins(-4, 90, 125).Coins(-2, 140, 150, 0, 5).Coins(4, 160, 205)
            .Malus(-4, 50).Malus(4, 100)
            .End(0, 0, 210).Path(0, 4, 72, 4, 84, -4, 125, -4, 145, 4, 210, 4));

        // 6 - Canonnade : canons des deux côtés, à passer au bon moment (Maj pour accélérer, S pour freiner).
        list.Add(new SegmentDesign("06_Canonnade", 2)
            .Track(0, 210)
            .CanonLeft(45).CanonRight(85).CanonLeft(125).CanonRight(165)
            .Spike(0, 65).Spike(-4, 105).Spike(4, 145)
            .Coins(-4, 20, 60).Coins(4, 70, 100).Coins(0, 110, 140).Coins(-4, 150, 200)
            .End(0, 0, 210).Path(0, -4, 60, -4, 66, -4, 75, 4, 100, 4, 110, 0, 140, 0, 150, -4, 210, -4));

        // 7 - Grand saut : accélérateur + rampe, on vole au-dessus du vide jusqu'à la piste d'arrivée.
        list.Add(new SegmentDesign("07_GrandSaut", 2)
            .Track(0, 60).Accelerator(45).Ramp(60, 20, 15).Track(230, 330)
            .Coins(0, 10, 40).Coins(0, 250, 320).Spike(-4, 280).Spike(4, 305)
            .End(0, 0, 330).Path(0, 0, 270, 0, 330, 0));

        // 8 - Funambule : piste étroite coupée par deux trous à sauter, un canon à la fin.
        list.Add(new SegmentDesign("08_Funambule", 3)
            .Track(0, 60, 0, 0, 0.5f).Track(74, 140, 0, 0, 0.5f).Track(156, 220, 0, 0, 0.5f)
            .Gem(-1.8f, 35).Gem(0, 35).Gem(1.8f, 35).Gem(-1.8f, 110).Gem(0, 110).Gem(1.8f, 110)
            .Coins(0, 10, 30).Coin(0, 67, 4).Coins(0, 85, 105).Coin(0, 148, 4).Coins(0, 165, 215)
            .Malus(-2, 90).Malus(2, 125).CanonLeft(195)
            .End(0, 0, 220).Path(0, 0, 220, 0).Jump(56, 136));

        // 9 - Double téléporteur : mur qui fonce, portail vers une piste en hauteur, pics, second portail.
        list.Add(new SegmentDesign("09_DoubleTeleporteur", 3)
            .Track(0, 80).TrapForward(3, 62, 6).Spike(-4.5f, 22)
            .Teleporter(0, 72, new Vector3(-25, 9, 96))
            .Track(92, 175, -25, 8).Spike(-25, 110, 8).Spike(-29.5f, 130, 8).Spike(-20.5f, 130, 8).Spike(-25, 150, 8)
            .Teleporter(-25, 166, new Vector3(0, 1, 188), 8)
            .Track(182, 260)
            .Coins(-3.5f, 45, 68, 0, 6).Coins(-21, 100, 115, 8, 5).Coins(-25, 122, 138, 8, 5).Coins(-21, 145, 158, 8, 5).Coins(0, 195, 255)
            .CanonRight(230)
            .End(0, 0, 260).Path(0, 0, 28, 0, 36, -3.5f, 72, -3.5f, 92, -25, 100, -21, 115, -21, 122, -25, 138, -25, 144, -21, 160, -21, 166, -25, 185, 0, 260, 0));

        // 10 - Épreuve finale : murs à rouler, pics, canon, mur glissant et passage étroit.
        list.Add(new SegmentDesign("10_EpreuveFinale", 3)
            .Track(0, 250)
            .WallLeft(70).Spike(0, 50).Spike(4.5f, 50).Spike(0, 80).Spike(4.5f, 80)
            .CanonRight(115).TrapSideways(0, 155, 3, 3, 2.5f).Spike(-4.5f, 200).Spike(4.5f, 200)
            .Spike(-4.5f, 230).Spike(0, 230)
            .Coins(-4, 30, 100).Coins(0, 120, 140).Coins(0, 180, 215, 0, 5).Coins(4, 225, 245, 0, 5)
            .Malus(4, 120).Malus(-4, 170)
            .End(0, 0, 250).Path(0, 0, 35, 0, 45, -4.5f, 95, -4.5f, 105, 0, 140, 0, 148, 5.3f, 162, 5.3f, 170, 0, 215, 0, 222, 4.5f, 250, 4.5f));

        return list;
    }
}
