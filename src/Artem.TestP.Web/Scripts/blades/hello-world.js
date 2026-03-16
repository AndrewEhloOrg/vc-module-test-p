angular.module('Artem.TestP')
    .controller('Artem.TestP.helloWorldController', ['$scope', 'Artem.TestP.webApi', function ($scope, api) {
        var blade = $scope.blade;
        blade.title = 'TestP';

        blade.refresh = function () {
            api.get(function (data) {
                blade.title = 'TestP.blades.hello-world.title';
                blade.data = data.result;
                blade.isLoading = false;
            });
        };

        blade.refresh();
    }]);
