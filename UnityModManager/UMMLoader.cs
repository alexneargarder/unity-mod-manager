using BepInEx;
using BepInEx.Logging;
using System;
using System.IO;
using System.Reflection;

namespace UnityModManagerNet;

[BepInPlugin( "dev.alexneargarder.ummloader", "UMMLoader", "0.32.4" )]
public class UMMLoader : BaseUnityPlugin
{
    internal new static ManualLogSource Logger;

    private void Awake()
    {
        Logger = base.Logger;

        DontDestroyOnLoad( this );

        Logger.LogInfo( "Initializing UMM" );
        Injector.Run( true );
    }
}
