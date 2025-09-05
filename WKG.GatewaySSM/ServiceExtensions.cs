using WKG.GatewaySSM.Services;
using WKG.GatewaySSM.Services.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using WKG.General.Core.Domain;
using WKG.TUI;
using WKG.LTD;
using WKG.BigBus;
using WKG.Majenta;
using WKG.Uber;
using WKG.LondonPass;
using WKG.TourPass;
using WKG.HandPoint;
using WKG.GoldenTour;
using WKG.ToothBus;
using Microsoft.Extensions.Configuration;
using WKG.Distribusion;
using WKG.Distribusion.Interfaces;
using WKG.NationalExp;

//using Microsoft.Extensions.Configuration;


namespace WKG.GatewaySSM
{
    public static class ServiceExtensions
    {
        public static void AddTransactionService(this IServiceCollection services)
        {
           // services.AddScoped<IUserService, UserService>();



            services.AddScoped<ISampleService, SampleService>();
            services.AddScoped<ISSMService, SSMService>();

            services.AddScoped<ISSMTourService, SSMTourService>();
            services.AddScoped<ISSMLogService, SSMLogServices>();

            services.AddScoped<Func<Config, WKG.Tour.Core.ITourService>>(p =>
            {
                return new Func<Config, WKG.Tour.Core.ITourService>((configInfo) =>
                {
                    WKG.Tour.Core.ITourService service = null;
                    switch (configInfo.supp_map_id)
                    {
                        case "TUI":
                            service = new TUITourService(p.GetRequiredService<ILogger<TUITourService>>(), configInfo);
                            break;
                        case "Token":
                            service = new TUITourService(p.GetRequiredService<ILogger<TUITourService>>(), configInfo);
                            break;
                        case "BG":
                            service = new BigBusTourService(p.GetRequiredService<ILogger<BigBusTourService>>(), configInfo);
                            break;
                        case "GT2":
                            service = new GTTourService(p.GetRequiredService<ILogger<GTTourService>>(), configInfo);
                            break;
                        case "TB":
                            service = new TBTourService(p.GetRequiredService<ILogger<TBTourService>>(), configInfo);
                            break;
                        default:
                            break;
                    }
                    return service;
                });
            });

            services.AddScoped<Func<Config, WKG.Tour.Core.ITUIServiceOthers>>(p =>
            {
                return new Func<Config, WKG.Tour.Core.ITUIServiceOthers>((configInfo) =>
                {
                    WKG.Tour.Core.ITUIServiceOthers service = null;
                    switch (configInfo.supp_map_id)
                    {
                        case "TUI":
                            service = new TUITourService(p.GetRequiredService<ILogger<TUITourService>>(), configInfo);
                            break;
                        case "Token":
                            service = new TUITourService(p.GetRequiredService<ILogger<TUITourService>>(), configInfo);
                            break;
                        default:
                            break;
                    }
                    return service;
                });
            });


            services.AddScoped<ISSMTheatreService, SSMTheatreService>();

            services.AddScoped<Func<Config, WKG.Theatre.Core.ITheatreService>>(p =>
            {
                return new Func<Config, WKG.Theatre.Core.ITheatreService>((configInfo) =>
                {
                    WKG.Theatre.Core.ITheatreService service = null;
                    switch (configInfo.supp_map_id)
                    {
                        case "LTD":
                            service = new LTDTheatreService(p.GetRequiredService<ILogger<LTDTheatreService>>(), configInfo);
                            break;
                        
                        default:
                            break;
                    }
                    return service;
                });
            });

            services.AddScoped<ISSMTransferService, SSMTransferService>();

            services.AddScoped<Func<Config, WKG.Transfer.Core.ITransferService>>(p =>
            {
                return new Func<Config, WKG.Transfer.Core.ITransferService>((configInfo) =>
                {
                    WKG.Transfer.Core.ITransferService service = null;
                    switch (configInfo.supp_map_id)
                    {
                        case "UB":
                            service = new UberTransferService(p.GetRequiredService<ILogger<UberTransferService>>(), configInfo,p.GetRequiredService<IConfiguration>());
                            break;
                        case "MJ":
                            service = new MajentaTransferService(p.GetRequiredService<ILogger<MajentaTransferService>>(), configInfo);
                            break;
                        default:
                            break;
                    }
                    return service;
                });
            });
            
            services.AddScoped<Func<Config, WKG.Uber.Interfaces.IUberTransferService>>(p =>
            {
                return new Func<Config, WKG.Uber.Interfaces.IUberTransferService>((configInfo) =>
                {
                    WKG.Uber.Interfaces.IUberTransferService service = null;
                    switch (configInfo.supp_map_id)
                    {
                        case "UB":
                            service = new UberTransferService(p.GetRequiredService<ILogger<UberTransferService>>(), configInfo, p.GetRequiredService<IConfiguration>());
                            break;
                        default:
                            break;
                    }
                    return service;
                });
            });
            
            services.AddScoped<Func<Config, WKG.Majenta.Interfaces.IMajentaTransferService>>(p =>
            {
                return new Func<Config, WKG.Majenta.Interfaces.IMajentaTransferService>((configInfo) =>
                {
                    WKG.Majenta.Interfaces.IMajentaTransferService service = null;
                    switch (configInfo.supp_map_id)
                    {
                        case "MJ":
                            service = new MajentaTransferService(p.GetRequiredService<ILogger<MajentaTransferService>>(), configInfo);
                            break;
                        default:
                            break;
                    }
                    return service;
                });
            });

            services.AddScoped<ISSMTourPassService, SSMTourPassService>();


            services.AddScoped<Func<Config, WKG.TourPass.ITourPassService>>(p =>
            {
                return new Func<Config, WKG.TourPass.ITourPassService>((configInfo) =>
                {
                    WKG.TourPass.ITourPassService service = null;
                    switch (configInfo.supp_map_id)
                    {
                        case "LP":
                            service = new LPTourPassService(p.GetRequiredService<ILogger<LPTourPassService>>(), configInfo);
                            break;
                        default:
                            break;
                    }
                    return service;
                });
            });

            services.AddScoped<ISSMCartService, SSMCartService>();
            services.AddScoped<ISSMPDQService, SSMPDQService>();
           
            services.AddScoped<Func<Config, WKG.PDQ.Core.IPDQService>>(p =>
            {
                return new Func<Config, WKG.PDQ.Core.IPDQService>((configInfo) =>
                {
                    WKG.PDQ.Core.IPDQService service = null;
                    service = new HandPointService(p.GetRequiredService<ILogger<HandPointService>>(), configInfo);
                    
                    return service;
                });
            });
            services.AddScoped<ISSMCoachService, SSMCoachService>();
            services.AddScoped<ICommonDbConnectServices, CommonDbConnectServices>();
            services.AddScoped<ILogDetailsService, LogDetailsService>();

            services.AddScoped<Func<Config, WKG.Coach.Core.ICoachService>>(p =>
            {
                return new Func<Config, WKG.Coach.Core.ICoachService>((configInfo) =>
                {
                    WKG.Coach.Core.ICoachService service = null;
                    switch (configInfo.supp_map_id)
                    {
                        case "DB":
                            service = new DistribusionCoachService(p.GetRequiredService<ILogger<DistribusionCoachService>>(), configInfo);
                            break;
                        case "NX":
                            service = new NationalExpService(p.GetRequiredService<ILogger<NationalExpService>>(), configInfo);
                            break;

                    }
                    return service;
                });
            });

            services.AddScoped<Func<Config, WKG.Distribusion.Interfaces.IDistribusionCoachService>>(p =>
            {
                return new Func<Config, WKG.Distribusion.Interfaces.IDistribusionCoachService>((configInfo) =>
                {
                    WKG.Distribusion.Interfaces.IDistribusionCoachService service = null;
                    switch (configInfo.supp_map_id)
                    {
                        case "DB":
                            service = new DistribusionCoachService(p.GetRequiredService<ILogger<DistribusionCoachService>>(), configInfo);
                            break;
                    }
                    return service;
                });
            });

            services.AddScoped<Func<Config, WKG.NationalExp.Interfaces.INationalExpService>>(p =>
            {
                return new Func<Config, WKG.NationalExp.Interfaces.INationalExpService>((configInfo) =>
                {
                    WKG.NationalExp.Interfaces.INationalExpService service = null;
                    switch (configInfo.supp_map_id)
                    {
                        case "NX":
                            service = new NationalExpService(p.GetRequiredService<ILogger<NationalExpService>>(), configInfo);
                            break;
                    }
                    return service;
                });
            });

            services.AddScoped<ISSMAllCoachServices, SSMAllCoachServices>();
            // ftp service
            services.AddScoped<FtpService>();

            // Ai service 
            services.AddScoped<IAIService, AIService>();

        }
    }
}
