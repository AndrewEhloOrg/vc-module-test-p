// Call this to register your module to main application
var moduleName = 'Artem.TestP';

if (AppDependencies !== undefined) {
    AppDependencies.push(moduleName);
}

angular.module(moduleName, [])
    .config(['$stateProvider',
        function ($stateProvider) {
            $stateProvider
                .state('workspace.TestPState', {
                    url: '/test-p',
                    templateUrl: '$(Platform)/Scripts/common/templates/home.tpl.html',
                    controller: [
                        'platformWebApp.bladeNavigationService',
                        function (bladeNavigationService) {
                            var newBlade = {
                                id: 'blade1',
                                controller: 'Artem.TestP.helloWorldController',
                                template: 'Modules/$(Artem.TestP)/Scripts/blades/hello-world.html',
                                isClosingDisabled: true,
                            };
                            bladeNavigationService.showBlade(newBlade);
                        }
                    ]
                });
        }
    ])
    .run(['platformWebApp.mainMenuService', '$state',
        function (mainMenuService, $state) {
            //Register module in main menu
            var menuItem = {
                path: 'browse/test-p',
                icon: 'fa fa-cube',
                title: 'TestP',
                priority: 100,
                action: function () { $state.go('workspace.TestPState'); },
                permission: 'test-p:access',
            };
            mainMenuService.addMenuItem(menuItem);
        }
    ]);
