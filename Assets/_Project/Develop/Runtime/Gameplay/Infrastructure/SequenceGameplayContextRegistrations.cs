using Assets._Project.Develop.Runtime.Configs.Gameplay;
using Assets._Project.Develop.Runtime.Gameplay.Cycle;
using Assets._Project.Develop.Runtime.Gameplay.Results;
using Assets._Project.Develop.Runtime.Gameplay.Sequence;
using Assets._Project.Develop.Runtime.Infrastructure.DI;
using Assets._Project.Develop.Runtime.Meta.Features.GameStats;
using Assets._Project.Develop.Runtime.Meta.Features.Wallet;
using Assets._Project.Develop.Runtime.UI.Core;
using Assets._Project.Develop.Runtime.UI.Gameplay;
using Assets._Project.Develop.Runtime.Utilities.AssetsManagement;
using Assets._Project.Develop.Runtime.Utilities.ConfigsManagement;
using Assets._Project.Develop.Runtime.Utilities.CoroutinesManagement;
using Assets._Project.Develop.Runtime.Utilities.DataManagement.DataProviders;
using Assets._Project.Develop.Runtime.Utilities.SceneManagement;
using Object = UnityEngine.Object;

namespace Assets._Project.Develop.Runtime.Gameplay.Infrastructure
{
    public class SequenceGameplayContextRegistrations
    {
        public static void Process(DIContainer container, GameplayInputArgs args)
        {
            container.RegisterAsSingle(CreateUIRoot).NonLazy();
            container.RegisterAsSingle(c => CreateSequenceGenerator(c, args));
            container.RegisterAsSingle(CreateSequenceInputChecker);
            container.RegisterAsSingle(CreateGameResultService);
            container.RegisterAsSingle(c => CreateGameplayCycle(c, args));
            container.RegisterAsSingle(CreateGameplayPresentersFactory);
            container.RegisterAsSingle(CreateGameplayScreenPresenter).NonLazy();
        }

        private static UIRoot CreateUIRoot(DIContainer c)
        {
            UIRoot uiRootPrefab = c.Resolve<ResourcesAssetsLoader>().Load<UIRoot>("UI/UIRoot");

            return Object.Instantiate(uiRootPrefab);
        }

        private static SequenceGenerator CreateSequenceGenerator(DIContainer c, GameplayInputArgs args)
        {
            SequenceConfig config = c.Resolve<ConfigsProviderService>().GetConfig<SequenceConfig>();

            return new SequenceGenerator(config.GetSymbols(args.Mode), config.SequenceLength);
        }

        private static SequenceInputChecker CreateSequenceInputChecker(DIContainer c)
            => new SequenceInputChecker();

        private static GameResultService CreateGameResultService(DIContainer c)
            => new GameResultService(
                c.Resolve<WalletService>(),
                c.Resolve<GameStatsService>(),
                c.Resolve<PlayerDataProvider>(),
                c.Resolve<ICoroutinesPerformer>(),
                c.Resolve<ConfigsProviderService>().GetConfig<GameRewardsConfig>());

        private static GameplayCycle CreateGameplayCycle(DIContainer c, GameplayInputArgs args)
            => new GameplayCycle(
                c.Resolve<SequenceGenerator>(),
                c.Resolve<SequenceInputChecker>(),
                c.Resolve<GameResultService>(),
                c.Resolve<SceneSwitcherService>(),
                c.Resolve<ICoroutinesPerformer>(),
                args);

        private static GameplayPresentersFactory CreateGameplayPresentersFactory(DIContainer c)
            => new GameplayPresentersFactory(c);

        private static GameplayScreenPresenter CreateGameplayScreenPresenter(DIContainer c)
        {
            UIRoot uiRoot = c.Resolve<UIRoot>();

            GameplayScreenView view = c.Resolve<ViewsFactory>()
                .Create<GameplayScreenView>(ViewIDs.GameplayScreenView, uiRoot.HUDLayer);

            return c.Resolve<GameplayPresentersFactory>().CreateGameplayScreenPresenter(view);
        }
    }
}