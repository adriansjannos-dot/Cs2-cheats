using FovChangerTutorial;
using Swed64;

// init swed
Swed swed = new Swed("cs2");

// get client moudle 
IntPtr client = swed.GetModuleBase("client.dll");

// init menu reader
Renderer renderer = new Renderer();
renderer.Start().Wait();

// get offsets
int dwLocalPlayerPawn = 0x23A5238;

// client.dll.cs
int m_pCameraServices = 0x1240;
int m_iFOV = 0x290;
int m_bIsScoped = 0x1C78;

while (true)
{
    uint desiredFOV = (uint)renderer.fov;
    // get pawn
    IntPtr localPlayerPawn = swed.ReadPointer(client, dwLocalPlayerPawn);
    // get camera service
    IntPtr CameraServices = swed.ReadPointer(localPlayerPawn, m_pCameraServices);
    // current FOV
    uint currentFOV = swed.ReadUInt(CameraServices + m_iFOV);
    // if scoped, we don't wirte
    bool isScoped = swed.ReadBool(localPlayerPawn, m_bIsScoped);

    if (!isScoped && currentFOV != desiredFOV)
    {
        swed.WriteUInt(CameraServices + m_iFOV, desiredFOV);
    }
}