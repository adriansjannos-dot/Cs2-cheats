using Swed64;
using System.ComponentModel;
using System.Runtime.InteropServices;


// init swed

Swed swed = new Swed("cs2");

// get client.dll base
IntPtr client = swed.GetModuleBase("client.dll");

// offsets needed
int attack = 0x2094F80;
int dwLocalPlayerPawn = 0x23A5238;
int dwEntityList = 0x254FE80;

// client.dll.cs
int m_iIDEntIndex = 0x342C;
int m_iTeamNum = 0x3E7;

// trigger bot hotkey

int HOTKEY = 0x45;

// trigger bot loop

while (true)
{
    // get entity list
    IntPtr entityList = swed.ReadPointer(client, dwEntityList);
    IntPtr localPlayerPawn = swed.ReadPointer(client, dwLocalPlayerPawn);

    // get our team and chrosshair id
    int team = swed.ReadInt(localPlayerPawn, m_iTeamNum);
    int entIndex = swed.ReadInt(localPlayerPawn, m_iIDEntIndex);

    // print index to console
    Console.WriteLine($"Crosshair/Entity ID: {entIndex}");

    // if entity in chrosshair
    if (entIndex != -1)
    {
        // get controller
        IntPtr listEntry = swed.ReadPointer(entityList, 0x8 * ((entIndex & 0x7FFF) >> 9) + 0x10);

        // get the pawn from that controller
        IntPtr currentPawn = swed.ReadPointer(listEntry, 0x70 * (entIndex & 0x1FF));

        // get entity team
        int entityTeam = swed.ReadInt(currentPawn, m_iTeamNum);

        if (team != entityTeam)
        {
            if (GetAsyncKeyState(HOTKEY) < 0)
            {
                swed.WriteInt(client, attack, 65537);
                Thread.Sleep(10);
                swed.WriteInt(client, attack, 256);
                Thread.Sleep(10);
            }
        }
    }

    Thread.Sleep(2);
}

// import to handle hotkey
[DllImport("user32.dll")]
static extern short GetAsyncKeyState(int vKey);

