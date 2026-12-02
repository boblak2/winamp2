using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Music.Api;
using Music.Core;
using Storage;
using System.Configuration;
using System.Data;
using System.Windows;
using WinAmp2.ViewModels;

namespace WinAmp2;

/// <summary>
/// Interaction logic for App.xaml
/// </summary>
public partial class App : Application
{



    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        HostApplicationBuilder builder = Host.CreateApplicationBuilder();

        builder.Services.AddTransient<MainWindow>();
        builder.Services.AddTransient<MainWindowViewModel>();

        builder.Services.AddSingleton<IMusic, MusicService>();

        builder.Services.AddSingleton<StorageService>();

        IHost host = builder.Build();

        MainWindow window = host.Services.GetRequiredService<MainWindow>();
        window.Show();

    }

}
