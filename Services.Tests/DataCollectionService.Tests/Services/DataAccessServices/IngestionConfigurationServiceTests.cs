using Microsoft.VisualStudio.TestTools.UnitTesting;                  // MSTest framework
using Moq;                                                           // For mocking dependencies
using DataCollectionService.Services.DataAccessServices;             // Target service
using DataCollectionService.Repositories;                            // Repository interface
using Models.DataCollection;                                         // Resource model
using DataCollectionService.Entities;                                // Entity model
using Models.Mapping;                                                // Mapper interface
using System.Collections.Generic;

namespace DataFlow.Tests.Services
{
    [TestClass]
    public class IngestionConfigurationServiceTests
    {
        private Mock<IIngestionConfigurationRepository> repoMock;     // Mock repository
        private Mock<IEntityResourceMapper<IngestionConfigurationEntity, IngestionConfigurationResource>> mapperMock;
        private IngestionConfigurationService service;                // Service under test

        [TestInitialize]
        public void Setup()
        {
            // Create mocks before each test
            repoMock = new Mock<IIngestionConfigurationRepository>();
            mapperMock = new Mock<IEntityResourceMapper<IngestionConfigurationEntity, IngestionConfigurationResource>>();

            // Instantiate the service with mocks
            service = new IngestionConfigurationService(repoMock.Object, mapperMock.Object);
        }

        [TestMethod]
        public void GetAllConfigurations_ShouldReturnMappedResources()
        {
            // Arrange
            var entities = new List<IngestionConfigurationEntity>
            {
                new IngestionConfigurationEntity { Id = 1, Tickers = "AAPL" },
                new IngestionConfigurationEntity { Id = 2, Tickers = "MSFT" }
            };

            var mappedResources = new List<IngestionConfigurationResource>
            {
                new IngestionConfigurationResource { Id = 1, Tickers = "AAPL" },
                new IngestionConfigurationResource { Id = 2, Tickers = "MSFT" }
            };

            repoMock.Setup(r => r.GetAll()).Returns(entities);
            mapperMock.Setup(m => m.MapToResource(It.IsAny<IngestionConfigurationEntity>()))
                      .Returns<IngestionConfigurationEntity>(e => mappedResources.Find(x => x.Id == e.Id)!);

            // Act
            var result = service.GetAllConfigurations();

            // Assert
            Assert.AreEqual(2, result.Count(), "Expected 2 mapped configurations");
            Assert.AreEqual("AAPL", result.First().Tickers);
        }

        [TestMethod]
        public void GetById_ShouldReturnMappedResource_WhenEntityExists()
        {
            // Arrange
            var entity = new IngestionConfigurationEntity { Id = 10, Tickers = "TSLA" };
            var resource = new IngestionConfigurationResource { Id = 10, Tickers = "TSLA" };

            repoMock.Setup(r => r.GetById(10)).Returns(entity);
            mapperMock.Setup(m => m.MapToResource(entity)).Returns(resource);

            // Act
            var result = service.GetById(10);

            // Assert
            Assert.IsNotNull(result, "Result should not be null");
            Assert.AreEqual("TSLA", result.Tickers);
        }

        [TestMethod]
        [ExpectedException(typeof(KeyNotFoundException))]
        public void GetById_ShouldThrow_WhenEntityNotFound()
        {
            // Arrange
            repoMock.Setup(r => r.GetById(It.IsAny<int>())).Returns((IngestionConfigurationEntity)null);

            // Act
            service.GetById(999);
        }

        [TestMethod]
        public void Create_ShouldReturnMappedCreatedResource()
        {
            // Arrange
            var inputResource = new IngestionConfigurationResource { Id = 0, Tickers = "GOOG" };
            var entity = new IngestionConfigurationEntity { Id = 0, Tickers = "GOOG" };
            var createdEntity = new IngestionConfigurationEntity { Id = 5, Tickers = "GOOG" };
            var createdResource = new IngestionConfigurationResource { Id = 5, Tickers = "GOOG" };

            mapperMock.Setup(m => m.MapToEntity(inputResource)).Returns(entity);
            repoMock.Setup(r => r.Create(entity)).Returns(createdEntity);
            mapperMock.Setup(m => m.MapToResource(createdEntity)).Returns(createdResource);

            // Act
            var result = service.Create(inputResource);

            // Assert
            Assert.AreEqual(5, result.Id, "Returned resource should have new ID");
            Assert.AreEqual("GOOG", result.Tickers);
        }

        [TestMethod]
        public void Delete_ShouldCallRepositoryDeleteById()
        {
            // Arrange
            int id = 123;

            // Act
            service.Delete(id);

            // Assert
            repoMock.Verify(r => r.DeleteById(id), Times.Once);
        }
    }
}