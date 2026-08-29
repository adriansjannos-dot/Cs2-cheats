using BasicESPtutorial;
using BasicESPTutorial12;
using Swed64;
using System.Numerics;

// main logic

// init swed
Swed swed = new Swed("cs2");

// get client module
IntPtr client = swed.GetModuleBase("client.dll");

// init render
Renderer renderer = new Renderer();
Thread renderThread = new Thread(new ThreadStart(renderer.Start().Wait));
renderThread.Start();

// get screen size
Vector2 screenSize = renderer.screenSize;

List<Entity> entities = new List<Entity>();
Entity localPlayer = new Entity();

// this is the latest Offsets in cs2 2026 so donat change this. you donat need to do enything just copy the exect code and you while get the wallhack.

// Offsets.cs
int dwEntityList = 0x2554050;
int dwViewMatrix = 0x23AE550;
int dwLocalPlayerPawn = 0x23A9118;

// client.dll.cs
int m_vOldOrigin = 0x13B8;
int m_iTeamNum = 0x3E7;
int m_lifeState = 0x354;
int m_hPlayerPawn = 0x914;
int m_vecViewOffset = 0xE78;
int m_iHealth = 0x34C;
int m_iszPlayerName = 0x6F4;
int m_modelState = 0x140;
int m_pGameSceneNode = 0x330;

// now the main logic code

while (true)
{
    entities.Clear();

    // get entity list
    IntPtr entityList = swed.ReadPointer(client, dwEntityList);

    IntPtr listEntry = swed.ReadPointer(entityList, 0x10);

    // get localPlayer
    IntPtr localPlayerPawn = swed.ReadPointer(client, dwLocalPlayerPawn);

    // get team
    localPlayer.team = swed.ReadInt(localPlayerPawn, m_iTeamNum);

    // loop trough
    for (int i = 0; i < 64; i++)
    {
        // get current
        IntPtr currentController = swed.ReadPointer(listEntry, i * 0x70);

        if (currentController == IntPtr.Zero) continue;

        // get pawn handle 
        int pawnHandle = swed.ReadInt(currentController, m_hPlayerPawn);
        if (pawnHandle == 0) continue;

        IntPtr listEntry2 = swed.ReadPointer(entityList, 0x8 * ((pawnHandle & 0x7FFF) >> 9) + 0x10);
        if (listEntry2 == IntPtr.Zero) continue;

        // current pawn
        IntPtr currentPawn = swed.ReadPointer(listEntry2, 0x70 * (pawnHandle & 0x1FF));
        if (currentPawn == IntPtr.Zero) continue;

        // check if lifestate 
        int lifeState = swed.ReadInt(currentPawn, m_lifeState);
        if (lifeState != 256) continue;

        // get matrix
        float[] viewMatrix = swed.ReadMatrix(client + dwViewMatrix);

        IntPtr sceneNode = swed.ReadPointer(currentPawn, m_pGameSceneNode);
        IntPtr boneMatrix = swed.ReadPointer(sceneNode, m_modelState + 0x80);

        //
        Entity entity = new Entity();

        entity.name = swed.ReadString(currentController, m_iszPlayerName, 16).Split("\0")[0];
        entity.team = swed.ReadInt(currentPawn, m_iTeamNum);
        entity.health = swed.ReadInt(currentPawn, m_iHealth);
        entity.position = swed.ReadVec(currentPawn, m_vOldOrigin);
        entity.viewOffset = swed.ReadVec(currentPawn, m_vecViewOffset);
        entity.position2D = Calculate.WorldToScreen(viewMatrix, entity.position, screenSize);
        entity.viewPosition2D = Calculate.WorldToScreen(viewMatrix, Vector3.Add(entity.position, entity.viewOffset), screenSize);
        entity.distance = Vector3.Distance(entity.position, localPlayer.position);
        entity.bones = Calculate.ReadBones(boneMatrix, swed);
        entity.bones2d = Calculate.ReadBones2d(entity.bones, viewMatrix, screenSize);

        entities.Add(entity);
    }
    // update
    renderer.UpdateLocalPlayer(localPlayer);
    renderer.UpdateEntities(entities);

    Thread.Sleep(1);
}
