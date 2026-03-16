angular.module('Artem.TestP')
    .factory('Artem.TestP.webApi', ['$resource', function ($resource) {
        return $resource('api/test-p');
    }]);
