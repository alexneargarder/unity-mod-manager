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

    internal static readonly string PluginPath = Path.GetDirectoryName( typeof( UMMLoader ).Assembly.Location );
    internal static readonly string BinariesPath = Path.Combine( PluginPath, "bin" );

    private Assembly CurrentDomainOnAssemblyResolve( object sender, ResolveEventArgs args )
    {
        var name = new AssemblyName( args.Name );

        if ( name.Name.Equals( "UnityModManager", StringComparison.InvariantCultureIgnoreCase ) )
            return Assembly.GetExecutingAssembly();

        string candidate = Path.Combine( BinariesPath, $"{name.Name}.dll" );

        if ( File.Exists( candidate ) )
            return Assembly.LoadFile( candidate );

        return null;
    }

    private void Awake()
    {
        Logger = base.Logger;

        AppDomain.CurrentDomain.AssemblyResolve += CurrentDomainOnAssemblyResolve;

        DontDestroyOnLoad( this );

        Logger.LogInfo( "Initializing UMM" );
        Injector.Run( true );
    }
}
