export interface AppConfiguration {
    apiUrl: string;
    useAsServeless: boolean;
    disableAuthentication: boolean;
    authenticationApi: string;
    notificationHubUrl: string;
    newsFeedMethod: string,
    statisticsSentimentCounterUpdateMethod: string;
    statisticsTickerCounterUpdateMethod: string
}