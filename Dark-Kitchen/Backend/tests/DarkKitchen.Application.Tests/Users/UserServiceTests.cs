using System.Linq.Expressions;
using AutoMapper;
using DarkKitchen.Application.DTOs.User.Request;
using DarkKitchen.Application.DTOs.User.Response;
using DarkKitchen.Application.Interfaces.Services;
using DarkKitchen.Application.Interfaces.Validators;
using DarkKitchen.Application.Services.Users;
using DarkKitchen.Domain.Entities;
using DarkKitchen.Domain.Enums;
using DarkKitchen.Domain.Exceptions;
using DarkKitchen.Domain.Exceptions.Entities;
using DarkKitchen.Domain.Interfaces;
using Moq;

namespace DarkKitchen.Application.Tests.Users;

[TestClass]
public class UserServiceTests
{
    private Mock<IRepository<User>> _userRepositoryMock = null!;
    private Mock<IRepository<Order>> _orderRepositoryMock = null!;
    private Mock<IMapper> _mapperMock = null!;
    private Mock<IUserValidator> _validatorMock = null!;
    private IUserService _service = null!;
    private CreateUserRequest _validRequest = null!;

    [TestInitialize]
    public void Setup()
    {
        _userRepositoryMock = new Mock<IRepository<User>>();
        _orderRepositoryMock = new Mock<IRepository<Order>>();
        _mapperMock = new Mock<IMapper>();
        _validatorMock = new Mock<IUserValidator>();
        _service = new UserService(_userRepositoryMock.Object, _orderRepositoryMock.Object, _mapperMock.Object, _validatorMock.Object);

        _userRepositoryMock
            .Setup(r => r.Add(It.IsAny<User>()))
            .Returns((User user) => user);

        _validRequest = new CreateUserRequest
        {
            FirstName = "Ana",
            LastName = "Lopez",
            Email = "ana@demo.com",
            CountryCode = "UY",
            Phone = "91234567",
            Password = "Secure@Password1!"
        };
    }

    [TestMethod]
    public async Task Create_WhenInfoIsCorrect_ShouldReturnNewClient()
    {
        _userRepositoryMock
            .Setup(r => r.Exist(It.IsAny<Expression<Func<User, bool>>>()))
            .Returns(false);

        var request = new CreateUserRequest
        {
            FirstName = "Ana",
            LastName = "Lopez",
            Email = "ana@demo.com",
            CountryCode = "UY",
            Phone = "91234567",
            Password = "Secure@Password1!"
        };

        _mapperMock
            .Setup(m => m.Map<UserResponse>(It.IsAny<User>()))
            .Returns((User user) => new UserResponse
            {
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                CountryCode = user.CountryCode,
                Phone = user.Phone,
                Role = user.Role.ToString()
            });

        var response = await _service.CreateClient(request);

        Assert.AreEqual(request.FirstName, response.FirstName);
        Assert.AreEqual(request.LastName, response.LastName);
        Assert.AreEqual(request.Email, response.Email);
        Assert.AreEqual(request.CountryCode, response.CountryCode);
        Assert.AreEqual(request.Phone, response.Phone);

        _userRepositoryMock.Verify(r => r.Add(It.Is<User>(u =>
            u.FirstName == "Ana"
            && u.LastName == "Lopez"
            && u.Email == "ana@demo.com"
            && u.CountryCode == "UY"
            && u.Phone == "91234567"
            && u.Role == Roles.Client)), Times.Once);
    }

    [TestMethod]
    public async Task Create_WhenInfoIsCorrect_ShouldAssignRoleClient()
    {
        _mapperMock
            .Setup(m => m.Map<UserResponse>(It.IsAny<User>()))
            .Returns((User user) => new UserResponse
            {
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                CountryCode = user.CountryCode,
                Phone = user.Phone,
                Role = user.Role.ToString()
            });

        var request = _validRequest;

        var response = await _service.CreateClient(request);

        Assert.AreEqual("Client", response.Role);
    }

    [TestMethod]
    public async Task Create_WhenEmailAlreadyExists_ShouldThrowException()
    {
        _userRepositoryMock
            .Setup(r => r.Exist(It.IsAny<Expression<Func<User, bool>>>()))
            .Returns(true);

        var request = _validRequest;

        var exception = await Assert.ThrowsExceptionAsync<EntityAlreadyExistsException>(
            () => _service.CreateClient(request));

        Assert.AreEqual(
            $"User with Email '{request.Email}' already exists",
            exception.Message);
    }

    [TestMethod]
    public async Task Create_WhenFirstNameIsEmpty_ShouldThrowValidationException()
    {
        var validatorMock = new Mock<IUserValidator>();
        _ = validatorMock
            .Setup(v => v.ValidateForClientCreation(It.IsAny<CreateUserRequest>()))
            .Throws(new ValidationException("firstName", "El campo firstName es requerido"));

        var service = new UserService(
            _userRepositoryMock.Object,
            _orderRepositoryMock.Object,
            _mapperMock.Object,
            validatorMock.Object);

        var request = new CreateUserRequest
        {
            FirstName = string.Empty,
            LastName = "Lopez",
            Email = "ana@demo.com",
            CountryCode = "UY",
            Phone = "91234567",
            Password = "Secure@Password1!"
        };

        var exception = await Assert.ThrowsExceptionAsync<ValidationException>(
            () => service.CreateClient(request));

        Assert.AreEqual("firstName", exception.Field);

        _userRepositoryMock.Verify(r => r.Add(It.IsAny<User>()), Times.Never);
    }

    [TestMethod]
    public async Task Create_WhenAdded_ShouldReturnEntityFromRepository()
    {
        var repositoryClient = new User();
        var expectedResponse = new UserResponse { Id = repositoryClient.Id };

        _userRepositoryMock
            .Setup(r => r.Add(It.IsAny<User>()))
            .Returns(repositoryClient);

        _mapperMock
            .Setup(m => m.Map<UserResponse>(repositoryClient))
            .Returns(expectedResponse);

        var response = await _service.CreateClient(_validRequest);

        Assert.AreEqual(repositoryClient.Id, response.Id);
    }

    [TestMethod]
    public async Task CreateInternalUser_WhenValidAdminRequest_ShouldReturnUserWithAdminRole()
    {
        _userRepositoryMock
            .Setup(r => r.Exist(It.IsAny<Expression<Func<User, bool>>>()))
            .Returns(false);

        _mapperMock
            .Setup(m => m.Map<UserResponse>(It.IsAny<User>()))
            .Returns((User user) => new UserResponse
            {
                FirstName = user.FirstName,
                Email = user.Email,
                Role = user.Role.ToString()
            });

        var request = new CreateUserRequest
        {
            FirstName = "Carlos",
            LastName = "Gomez",
            Email = "carlos@demo.com",
            CountryCode = "UY",
            Phone = "095700075",
            Password = "Secure@Password1!",
            Role = "Admin"
        };

        var response = await _service.CreateInternalUser(request);

        Assert.AreEqual("Admin", response.Role);
    }

    [TestMethod]
    public async Task CreateInternalUser_WhenValidDispatcherRequest_ShouldReturnUserWithDispatcherRole()
    {
        _mapperMock
            .Setup(m => m.Map<UserResponse>(It.IsAny<User>()))
            .Returns((User user) => new UserResponse { Role = user.Role.ToString() });

        var request = new CreateUserRequest
        {
            FirstName = "Carlos",
            LastName = "Gomez",
            Email = "carlos@demo.com",
            CountryCode = "UY",
            Phone = "095700075",
            Password = "Secure@Password1!",
            Role = "Dispatcher"
        };

        var response = await _service.CreateInternalUser(request);

        Assert.AreEqual("Dispatcher", response.Role);
    }

    [TestMethod]
    public async Task CreateInternalUser_WhenEmailAlreadyExists_ShouldThrowEntityAlreadyExistsException()
    {
        _userRepositoryMock
            .Setup(r => r.Exist(It.IsAny<Expression<Func<User, bool>>>()))
            .Returns(true);

        var request = new CreateUserRequest
        {
            FirstName = "Carlos",
            LastName = "Gomez",
            Email = "carlos@demo.com",
            CountryCode = "UY",
            Phone = "095700075",
            Password = "Secure@Password1!",
            Role = "Admin"
        };

        await Assert.ThrowsExceptionAsync<EntityAlreadyExistsException>(
            () => _service.CreateInternalUser(request));

        _userRepositoryMock.Verify(r => r.Add(It.IsAny<User>()), Times.Never);
    }

    [TestMethod]
    public async Task CreateInternalUser_WhenValidationFails_ShouldThrowValidationException()
    {
        _validatorMock
            .Setup(v => v.ValidateForInternalUserCreation(It.IsAny<CreateUserRequest>()))
            .Throws(new ValidationException("role", "El campo role debe ser 'Admin' o 'Dispatcher'"));

        await Assert.ThrowsExceptionAsync<ValidationException>(
            () => _service.CreateInternalUser(_validRequest));

        _userRepositoryMock.Verify(r => r.Add(It.IsAny<User>()), Times.Never);
    }

    [TestMethod]
    public async Task CreateInternalUser_WhenCreated_ShouldCallRepositoryAddOnce()
    {
        _userRepositoryMock
            .Setup(r => r.Exist(It.IsAny<Expression<Func<User, bool>>>()))
            .Returns(false);

        var request = new CreateUserRequest
        {
            FirstName = "Carlos",
            LastName = "Gomez",
            Email = "carlos@demo.com",
            CountryCode = "UY",
            Phone = "095700075",
            Password = "Secure@Password1!",
            Role = "Admin"
        };

        await _service.CreateInternalUser(request);

        _userRepositoryMock.Verify(r => r.Add(It.Is<User>(u =>
            u.FirstName == "Carlos"
            && u.LastName == "Gomez"
            && u.Email == "carlos@demo.com"
            && u.CountryCode == "UY"
            && u.Phone == "095700075"
            && u.Role == Roles.Admin)), Times.Once);
    }

    [TestMethod]
    public async Task GetAllUsers_WhenCalled_ShouldReturnAllUsers()
    {
        var users = new List<User>
    {
        new User { FirstName = "Ana", Role = Roles.Client },
        new User { FirstName = "Carlos", Role = Roles.Admin },
        new User { FirstName = "Pedro", Role = Roles.Dispatcher }
    };

        _userRepositoryMock
            .Setup(r => r.GetAll(It.IsAny<Expression<Func<User, bool>>>(), It.IsAny<Expression<Func<User, object>>[]>()))
        .Returns((Expression<Func<User, bool>> pred, Expression<Func<User, object>>[] _) => users.Where(pred.Compile()).ToList());

        _mapperMock
            .Setup(m => m.Map<List<UserResponse>>(users))
            .Returns(users.Select(u => new UserResponse { FirstName = u.FirstName, Role = u.Role.ToString() }).ToList());

        var result = await _service.GetAllUsers(new GetUsersRequest());

        Assert.AreEqual(3, result.Count);
    }

    [TestMethod]
    public async Task GetAllUsers_WhenEmpty_ShouldReturnEmptyList()
    {
        _userRepositoryMock
            .Setup(r => r.GetAll(It.IsAny<Expression<Func<User, bool>>>(), It.IsAny<Expression<Func<User, object>>[]>()))
            .Returns([]);

        _mapperMock
            .Setup(m => m.Map<List<UserResponse>>(It.IsAny<List<User>>()))
            .Returns([]);

        var result = await _service.GetAllUsers(new GetUsersRequest());

        Assert.AreEqual(0, result.Count);
    }

    [TestMethod]
    public async Task GetAllUsers_ShouldCallRepositoryGetAllOnce()
    {
        _userRepositoryMock
            .Setup(r => r.GetAll(It.IsAny<Expression<Func<User, bool>>>(), It.IsAny<Expression<Func<User, object>>[]>()))
            .Returns([]);

        _mapperMock
            .Setup(m => m.Map<List<UserResponse>>(It.IsAny<List<User>>()))
            .Returns([]);

        await _service.GetAllUsers(new GetUsersRequest());

        _userRepositoryMock.Verify(r => r.GetAll(It.IsAny<Expression<Func<User, bool>>>(), It.IsAny<Expression<Func<User, object>>[]>()), Times.Once);
    }

    [TestMethod]
    public async Task GetAllUsers_ShouldNeverReturnDeletedUsers()
    {
        var users = new List<User>
    {
        new User { FirstName = "Ana", IsDeleted = false },
        new User { FirstName = "Carlos", IsDeleted = true }
    };

        _userRepositoryMock
            .Setup(r => r.GetAll(It.IsAny<Expression<Func<User, bool>>>(), It.IsAny<Expression<Func<User, object>>[]>()))
            .Returns((Expression<Func<User, bool>> pred, Expression<Func<User, object>>[] _) => users.Where(pred.Compile()).ToList());

        _mapperMock
            .Setup(m => m.Map<List<UserResponse>>(It.IsAny<List<User>>()))
            .Returns((List<User> u) => u.Select(x => new UserResponse { FirstName = x.FirstName }).ToList());

        var result = await _service.GetAllUsers(new GetUsersRequest());

        Assert.AreEqual(1, result.Count);
        Assert.AreEqual("Ana", result[0].FirstName);
    }

    [TestMethod]
    public async Task GetAllUsers_WhenRoleFilterProvided_ShouldReturnOnlyMatchingRoles()
    {
        var users = new List<User>
    {
        new() { FirstName = "Ana", Role = Roles.Client, IsDeleted = false },
        new() { FirstName = "Carlos", Role = Roles.Admin, IsDeleted = false },
        new() { FirstName = "Pedro", Role = Roles.Dispatcher, IsDeleted = false }
    };

        _userRepositoryMock
            .Setup(r => r.GetAll(It.IsAny<Expression<Func<User, bool>>>(), It.IsAny<Expression<Func<User, object>>[]>()))
            .Returns((Expression<Func<User, bool>> pred, Expression<Func<User, object>>[] _) => users.Where(pred.Compile()).ToList());

        _mapperMock
            .Setup(m => m.Map<List<UserResponse>>(It.IsAny<List<User>>()))
            .Returns((List<User> u) => u.Select(x => new UserResponse { FirstName = x.FirstName, Role = x.Role.ToString() }).ToList());

        var result = await _service.GetAllUsers(new GetUsersRequest { Roles = ["Admin"] });

        Assert.AreEqual(1, result.Count);
        Assert.AreEqual("Admin", result[0].Role);
    }

    [TestMethod]
    public async Task GetAllUsers_WhenFirstNameFilter_ShouldReturnMatchingUsers()
    {
        var users = new List<User>
    {
        new User { FirstName = "Carlos", LastName = "Gomez", Role = Roles.Admin, IsDeleted = false },
        new User { FirstName = "Maria", LastName = "Lopez", Role = Roles.Client, IsDeleted = false }
    };

        _userRepositoryMock
            .Setup(r => r.GetAll(It.IsAny<Expression<Func<User, bool>>>(), It.IsAny<Expression<Func<User, object>>[]>()))
            .Returns((Expression<Func<User, bool>> pred, Expression<Func<User, object>>[] _) => users.Where(pred.Compile()).ToList());

        _mapperMock
            .Setup(m => m.Map<List<UserResponse>>(It.IsAny<List<User>>()))
            .Returns((List<User> u) => u.Select(x => new UserResponse { FirstName = x.FirstName }).ToList());

        var result = await _service.GetAllUsers(new GetUsersRequest { FirstName = "mar" });

        Assert.AreEqual(1, result.Count);
        Assert.AreEqual("Maria", result[0].FirstName);
    }

    [TestMethod]
    public async Task GetAllUsers_WhenLastNameFilter_ShouldReturnMatchingUsers()
    {
        var users = new List<User>
    {
        new User { FirstName = "Carlos", LastName = "Gomez", Role = Roles.Admin, IsDeleted = false },
        new User { FirstName = "Maria", LastName = "Lopez", Role = Roles.Client, IsDeleted = false }
    };

        _userRepositoryMock
            .Setup(r => r.GetAll(It.IsAny<Expression<Func<User, bool>>>(), It.IsAny<Expression<Func<User, object>>[]>()))
            .Returns((Expression<Func<User, bool>> pred, Expression<Func<User, object>>[] _) => users.Where(pred.Compile()).ToList());

        _mapperMock
            .Setup(m => m.Map<List<UserResponse>>(It.IsAny<List<User>>()))
            .Returns((List<User> u) => u.Select(x => new UserResponse { LastName = x.LastName }).ToList());

        var result = await _service.GetAllUsers(new GetUsersRequest { LastName = "gom" });

        Assert.AreEqual(1, result.Count);
        Assert.AreEqual("Gomez", result[0].LastName);
    }

    [TestMethod]
    public async Task GetAllUsers_WhenMultipleRoles_ShouldReturnAllMatchingRoles()
    {
        var users = new List<User>
    {
        new() { FirstName = "Carlos", Role = Roles.Admin, IsDeleted = false },
        new() { FirstName = "Pedro", Role = Roles.Dispatcher, IsDeleted = false },
        new() { FirstName = "Ana", Role = Roles.Client, IsDeleted = false }
    };

        _userRepositoryMock
            .Setup(r => r.GetAll(It.IsAny<Expression<Func<User, bool>>>(), It.IsAny<Expression<Func<User, object>>[]>()))
            .Returns((Expression<Func<User, bool>> pred, Expression<Func<User, object>>[] _) => users.Where(pred.Compile()).ToList());

        _mapperMock
            .Setup(m => m.Map<List<UserResponse>>(It.IsAny<List<User>>()))
            .Returns((List<User> u) => u.Select(x => new UserResponse { Role = x.Role.ToString() }).ToList());

        var result = await _service.GetAllUsers(new GetUsersRequest { Roles = ["Admin", "Dispatcher"] });

        Assert.AreEqual(2, result.Count);
    }

    [TestMethod]
    public async Task GetAllUsers_WhenBothNameFilters_ShouldApplyAnd()
    {
        var users = new List<User>
    {
        new() { FirstName = "Carlos", LastName = "Gomez", Role = Roles.Admin, IsDeleted = false },
        new() { FirstName = "Carlos", LastName = "Lopez", Role = Roles.Dispatcher, IsDeleted = false },
        new() { FirstName = "Maria", LastName = "Gomez", Role = Roles.Client, IsDeleted = false }
    };

        _userRepositoryMock
            .Setup(r => r.GetAll(It.IsAny<Expression<Func<User, bool>>>(), It.IsAny<Expression<Func<User, object>>[]>()))
            .Returns((Expression<Func<User, bool>> pred, Expression<Func<User, object>>[] _) => users.Where(pred.Compile()).ToList());

        _mapperMock
            .Setup(m => m.Map<List<UserResponse>>(It.IsAny<List<User>>()))
            .Returns((List<User> u) => u.Select(x => new UserResponse { FirstName = x.FirstName, LastName = x.LastName }).ToList());

        var result = await _service.GetAllUsers(new GetUsersRequest { FirstName = "carlos", LastName = "gom" });

        Assert.AreEqual(1, result.Count);
        Assert.AreEqual("Carlos", result[0].FirstName);
        Assert.AreEqual("Gomez", result[0].LastName);
    }

    [TestMethod]
    public async Task UpdateUser_WhenValidRequest_ShouldReturnUpdatedUser()
    {
        var id = Guid.NewGuid();
        var existingUser = new User
        {
            FirstName = "Viejo",
            LastName = "Apellido",
            Email = "viejo@demo.com",
            CountryCode = "UY",
            Phone = "095000000",
            Password = "OldPass@word123!",
            IsDeleted = false
        };
        var request = new UpdateUserRequest
        {
            FirstName = "Carlos",
            LastName = "Gomez",
            Email = "carlos@demo.com",
            CountryCode = "UY",
            Phone = "095700075"
        };
        var expectedResponse = new UserResponse { FirstName = "Carlos", Email = "carlos@demo.com" };

        _userRepositoryMock
            .Setup(r => r.Get(It.IsAny<Expression<Func<User, bool>>>()))
            .Returns(existingUser);
        _userRepositoryMock
            .Setup(r => r.Exist(It.IsAny<Expression<Func<User, bool>>>()))
            .Returns(false);
        _mapperMock
            .Setup(m => m.Map<UserResponse>(It.IsAny<User>()))
            .Returns(expectedResponse);

        var result = await _service.UpdateUser(id, request, Guid.NewGuid());

        Assert.AreEqual(expectedResponse, result);
    }

    [TestMethod]
    public async Task UpdateUser_WhenUserNotFound_ShouldThrowEntityNotFoundException()
    {
        _userRepositoryMock
            .Setup(r => r.Get(It.IsAny<Expression<Func<User, bool>>>()))
            .Throws(new EntityNotFoundException("Entity User not found"));

        await Assert.ThrowsExceptionAsync<EntityNotFoundException>(
            () => _service.UpdateUser(Guid.NewGuid(), new UpdateUserRequest
            {
                FirstName = "Carlos",
                LastName = "Gomez",
                Email = "carlos@demo.com",
                CountryCode = "UY",
                Phone = "095700075"
            }, Guid.NewGuid()));
    }

    [TestMethod]
    public async Task UpdateUser_WhenUserIsDeleted_ShouldThrowEntityNotFoundException()
    {
        var id = Guid.NewGuid();
        var deletedUser = new User { Id = id, IsDeleted = true };

        _userRepositoryMock
            .Setup(r => r.Get(It.IsAny<Expression<Func<User, bool>>>()))
            .Throws(new EntityNotFoundException($"Entity User not found"));

        await Assert.ThrowsExceptionAsync<EntityNotFoundException>(
            () => _service.UpdateUser(id, new UpdateUserRequest
            {
                FirstName = "Carlos",
                LastName = "Gomez",
                Email = "carlos@demo.com",
                CountryCode = "UY",
                Phone = "095700075"
            }, Guid.NewGuid()));
    }

    [TestMethod]
    public async Task UpdateUser_WhenEmailAlreadyInUseByOther_ShouldThrowEntityAlreadyExistsException()
    {
        var id = Guid.NewGuid();
        var existingUser = new User { Id = id, IsDeleted = false };

        _userRepositoryMock
            .Setup(r => r.Get(It.IsAny<Expression<Func<User, bool>>>()))
            .Returns(existingUser);
        _userRepositoryMock
            .Setup(r => r.Exist(It.IsAny<Expression<Func<User, bool>>>()))
            .Returns(true);

        await Assert.ThrowsExceptionAsync<EntityAlreadyExistsException>(
            () => _service.UpdateUser(id, new UpdateUserRequest
            {
                FirstName = "Carlos",
                LastName = "Gomez",
                Email = "carlos@demo.com",
                CountryCode = "UY",
                Phone = "095700075"
            }, Guid.NewGuid()));
    }

    [TestMethod]
    public async Task UpdateUser_WhenValidationFails_ShouldThrowValidationException()
    {
        _validatorMock
            .Setup(v => v.ValidateForUserUpdate(It.IsAny<UpdateUserRequest>()))
            .Throws(new ValidationException("firstName", "El campo firstName es requerido"));

        await Assert.ThrowsExceptionAsync<ValidationException>(
            () => _service.UpdateUser(Guid.NewGuid(), new UpdateUserRequest
            {
                FirstName = string.Empty,
                LastName = "Gomez",
                Email = "carlos@demo.com",
                CountryCode = "UY",
                Phone = "095700075"
            }, Guid.NewGuid()));

        _userRepositoryMock.Verify(r => r.Update(It.IsAny<User>()), Times.Never);
    }

    [TestMethod]
    public async Task UpdateUser_WhenPasswordIsNull_ShouldKeepExistingPassword()
    {
        var id = Guid.NewGuid();
        var originalPassword = "OldPass@word123!";
        var existingUser = new User { Id = id, Password = originalPassword, IsDeleted = false };
        User? capturedUser = null;

        _userRepositoryMock
            .Setup(r => r.Get(It.IsAny<Expression<Func<User, bool>>>()))
            .Returns(existingUser);
        _userRepositoryMock
            .Setup(r => r.Exist(It.IsAny<Expression<Func<User, bool>>>()))
            .Returns(false);
        _userRepositoryMock
            .Setup(r => r.Update(It.IsAny<User>()))
            .Callback<User>(u => capturedUser = u);
        _mapperMock
            .Setup(m => m.Map<UserResponse>(It.IsAny<User>()))
            .Returns(new UserResponse());

        await _service.UpdateUser(id, new UpdateUserRequest
        {
            FirstName = "Carlos",
            LastName = "Gomez",
            Email = "carlos@demo.com",
            CountryCode = "UY",
            Phone = "095700075",
            Password = null
        }, Guid.NewGuid());

        Assert.AreEqual(originalPassword, capturedUser!.Password);
    }

    [TestMethod]
    public async Task UpdateUser_WhenPasswordProvided_ShouldUpdatePassword()
    {
        var id = Guid.NewGuid();
        var existingUser = new User { Id = id, Password = "OldPass@word123!", IsDeleted = false };
        User? capturedUser = null;

        _userRepositoryMock
            .Setup(r => r.Get(It.IsAny<Expression<Func<User, bool>>>()))
            .Returns(existingUser);
        _userRepositoryMock
            .Setup(r => r.Exist(It.IsAny<Expression<Func<User, bool>>>()))
            .Returns(false);
        _userRepositoryMock
            .Setup(r => r.Update(It.IsAny<User>()))
            .Callback<User>(u => capturedUser = u);
        _mapperMock
            .Setup(m => m.Map<UserResponse>(It.IsAny<User>()))
            .Returns(new UserResponse());

        await _service.UpdateUser(id, new UpdateUserRequest
        {
            FirstName = "Carlos",
            LastName = "Gomez",
            Email = "carlos@demo.com",
            CountryCode = "UY",
            Phone = "095700075",
            Password = "NewSecure@Pass1!"
        }, Guid.NewGuid());

        Assert.AreEqual("NewSecure@Pass1!", capturedUser!.Password);
    }

    [TestMethod]
    public async Task UpdateUser_WhenCalled_ShouldCallRepositoryUpdateOnce()
    {
        var id = Guid.NewGuid();
        var existingUser = new User { Id = id, IsDeleted = false };

        _userRepositoryMock
            .Setup(r => r.Get(It.IsAny<Expression<Func<User, bool>>>()))
            .Returns(existingUser);
        _userRepositoryMock
            .Setup(r => r.Exist(It.IsAny<Expression<Func<User, bool>>>()))
            .Returns(false);
        _mapperMock
            .Setup(m => m.Map<UserResponse>(It.IsAny<User>()))
            .Returns(new UserResponse());

        await _service.UpdateUser(id, new UpdateUserRequest
        {
            FirstName = "Carlos",
            LastName = "Gomez",
            Email = "carlos@demo.com",
            CountryCode = "UY",
            Phone = "095700075"
        }, Guid.NewGuid());

        _userRepositoryMock.Verify(r => r.Update(existingUser), Times.Once);
    }

    [TestMethod]
    public void DeleteUser_WhenUserExists_ShouldMarkAsDeleted()
    {
        var id = Guid.NewGuid();
        var user = new User { Id = id, IsDeleted = false };

        _userRepositoryMock
            .Setup(r => r.Get(It.IsAny<Expression<Func<User, bool>>>()))
            .Returns(user);

        User? capturedUser = null;
        _userRepositoryMock
            .Setup(r => r.Update(It.IsAny<User>()))
            .Callback<User>(u => capturedUser = u);

        _service.DeleteUser(id, Guid.NewGuid());

        Assert.IsNotNull(capturedUser);
        Assert.IsTrue(capturedUser!.IsDeleted);
        _userRepositoryMock.Verify(r => r.Update(user), Times.Once);
    }

    [TestMethod]
    public async Task DeleteUser_WhenUserNotFound_ShouldThrowEntityNotFoundException()
    {
        _userRepositoryMock
            .Setup(r => r.Get(It.IsAny<Expression<Func<User, bool>>>()))
            .Throws(new EntityNotFoundException("Entity User not found"));

        var ex = await Assert.ThrowsExceptionAsync<EntityNotFoundException>(
            () => _service.DeleteUser(Guid.NewGuid(), Guid.NewGuid()));

        Assert.AreEqual("Entity User not found", ex.Message);
    }

    [TestMethod]
    public async Task DeleteUser_WhenUserAlreadyDeleted_ShouldThrowEntityNotFoundException()
    {
        _userRepositoryMock
            .Setup(r => r.Get(It.IsAny<Expression<Func<User, bool>>>()))
            .Throws(new EntityNotFoundException("Entity User not found"));

        var ex = await Assert.ThrowsExceptionAsync<EntityNotFoundException>(
            () => _service.DeleteUser(Guid.NewGuid(), Guid.NewGuid()));

        Assert.AreEqual("Entity User not found", ex.Message);
    }

    [TestMethod]
    public async Task UpdateUser_WhenTargetIsSameAsRequester_ShouldThrowSelfModificationException()
    {
        var userId = Guid.NewGuid();
        var request = new UpdateUserRequest { FirstName = "Carlos" };

        var ex = await Assert.ThrowsExceptionAsync<SelfModificationException>(
            () => _service.UpdateUser(userId, request, userId));

        Assert.AreEqual("You cannot modify your own account", ex.Message);
    }

    [TestMethod]
    public async Task DeleteUser_WhenTargetIsSameAsRequester_ShouldThrowSelfDeletionException()
    {
        var userId = Guid.NewGuid();

        var ex = await Assert.ThrowsExceptionAsync<SelfDeletionException>(
            () => _service.DeleteUser(userId, userId));

        Assert.AreEqual("You cannot delete your own account", ex.Message);
    }

    [TestMethod]
    public async Task GetClientOrders_WhenCalled_ShouldComputeTotalProducts()
    {
        var clientId = Guid.NewGuid();
        var order = new Order
        {
            ClientId = clientId,
            Items =
            [
                new OrderItem { Quantity = 2 },
                new OrderItem { Quantity = 3 }
            ]
        };

        _orderRepositoryMock
            .Setup(r => r.GetAll(It.IsAny<Expression<Func<Order, bool>>>(), It.IsAny<Expression<Func<Order, object>>[]>()))
            .Returns([order]);

        _mapperMock
            .Setup(m => m.Map<ClientOrderSummaryResponse>(order))
            .Returns(new ClientOrderSummaryResponse { Id = order.Id });

        var result = await _service.GetClientOrders(clientId, new GetClientOrdersRequest(), clientId);

        Assert.AreEqual(5, result.First().TotalProducts);
    }

    [TestMethod]
    public async Task GetClientOrders_WhenDateToIsBeforeDateFrom_ShouldThrowValidationException()
    {
        var clientId = Guid.NewGuid();
        await Assert.ThrowsExceptionAsync<ValidationException>(() =>
            _service.GetClientOrders(clientId, new GetClientOrdersRequest
            {
                DateFrom = new DateOnly(2026, 1, 31),
                DateTo = new DateOnly(2026, 1, 1)
            }, clientId));
    }

    [TestMethod]
    public async Task GetClientOrders_WhenDateRangeProvided_ShouldFilterByDateRange()
    {
        var clientId = Guid.NewGuid();
        var dateFrom = new DateOnly(2026, 1, 1);
        var dateTo = new DateOnly(2026, 1, 31);

        var insideRange = new Order { ClientId = clientId, CreatedAt = new DateTime(2026, 1, 15) };
        var outsideRange = new Order { ClientId = clientId, CreatedAt = new DateTime(2026, 2, 1) };
        var orders = new List<Order> { insideRange, outsideRange };

        _orderRepositoryMock
            .Setup(r => r.GetAll(It.IsAny<Expression<Func<Order, bool>>>(), It.IsAny<Expression<Func<Order, object>>[]>()))
            .Returns(
                (Expression<Func<Order, bool>> pred, Expression<Func<Order, object>>[] _) =>
                    orders.Where(pred.Compile()).ToList());

        _mapperMock
            .Setup(m => m.Map<ClientOrderSummaryResponse>(insideRange))
            .Returns(new ClientOrderSummaryResponse { Id = insideRange.Id });

        var result = await _service.GetClientOrders(
            clientId,
            new GetClientOrdersRequest { DateFrom = dateFrom, DateTo = dateTo },
            clientId);

        var list = result.ToList();
        Assert.AreEqual(1, list.Count);
        Assert.AreEqual(insideRange.Id, list[0].Id);
    }

    [TestMethod]
    public async Task GetClientOrders_WhenStatusIsInvalid_ShouldThrowValidationException()
    {
        var clientId = Guid.NewGuid();
        await Assert.ThrowsExceptionAsync<ValidationException>(() =>
            _service.GetClientOrders(clientId, new GetClientOrdersRequest { Status = "EstadoInvalido" }, clientId));
    }

    [TestMethod]
    public async Task GetClientOrders_WhenStatusProvided_ShouldFilterByStatus()
    {
        var clientId = Guid.NewGuid();

        var pending = new Order { ClientId = clientId, Status = OrderStatus.Pending };
        var prepared = new Order { ClientId = clientId, Status = OrderStatus.Prepared };
        var orders = new List<Order> { pending, prepared };

        _orderRepositoryMock
            .Setup(r => r.GetAll(It.IsAny<Expression<Func<Order, bool>>>(), It.IsAny<Expression<Func<Order, object>>[]>()))
            .Returns(
                (Expression<Func<Order, bool>> pred, Expression<Func<Order, object>>[] _) =>
                    orders.Where(pred.Compile()).ToList());

        _mapperMock
            .Setup(m => m.Map<ClientOrderSummaryResponse>(pending))
            .Returns(new ClientOrderSummaryResponse { Id = pending.Id });

        var result = await _service.GetClientOrders(
            clientId,
            new GetClientOrdersRequest { Status = "Pending" },
            clientId);

        var list = result.ToList();
        Assert.AreEqual(1, list.Count);
        Assert.AreEqual(pending.Id, list[0].Id);
    }

    [TestMethod]
    public async Task GetClientOrders_WhenCalled_ShouldFilterByClientId()
    {
        var clientId = Guid.NewGuid();
        var otherId = Guid.NewGuid();

        var myOrder = new Order { ClientId = clientId };
        var otherOrder = new Order { ClientId = otherId };
        var orders = new List<Order> { myOrder, otherOrder };

        _orderRepositoryMock
            .Setup(r => r.GetAll(It.IsAny<Expression<Func<Order, bool>>>(), It.IsAny<Expression<Func<Order, object>>[]>()))
            .Returns(
                (Expression<Func<Order, bool>> pred, Expression<Func<Order, object>>[] _) =>
                    orders.Where(pred.Compile()).ToList());

        _mapperMock
            .Setup(m => m.Map<ClientOrderSummaryResponse>(myOrder))
            .Returns(new ClientOrderSummaryResponse { Id = myOrder.Id });

        var result = await _service.GetClientOrders(clientId, new GetClientOrdersRequest(), clientId);

        var list = result.ToList();
        Assert.AreEqual(1, list.Count);
        Assert.AreEqual(myOrder.Id, list[0].Id);
    }

    [TestMethod]
    public async Task GetClientOrders_WhenIdDoesNotMatchCurrentUserId_ShouldThrowForbiddenOperationException()
    {
        var requestedId = Guid.NewGuid();
        var currentUserId = Guid.NewGuid();

        await Assert.ThrowsExceptionAsync<ForbiddenOperationException>(() =>
            _service.GetClientOrders(requestedId, new GetClientOrdersRequest(), currentUserId));

        _orderRepositoryMock.Verify(
            r => r.GetAll(It.IsAny<Expression<Func<Order, bool>>>(), It.IsAny<Expression<Func<Order, object>>[]>()),
            Times.Never);
    }

    [TestMethod]
    public async Task GetClientOrders_WhenOnlyDateFromProvided_ShouldSkipDateRangeValidationAndFilter()
    {
        var clientId = Guid.NewGuid();
        var dateFrom = new DateOnly(2026, 1, 1);

        var insideRange = new Order { ClientId = clientId, CreatedAt = new DateTime(2026, 1, 15) };
        var beforeRange = new Order { ClientId = clientId, CreatedAt = new DateTime(2025, 12, 31) };
        var orders = new List<Order> { insideRange, beforeRange };

        _orderRepositoryMock
            .Setup(r => r.GetAll(It.IsAny<Expression<Func<Order, bool>>>(), It.IsAny<Expression<Func<Order, object>>[]>()))
            .Returns(
                (Expression<Func<Order, bool>> pred, Expression<Func<Order, object>>[] _) =>
                    orders.Where(pred.Compile()).ToList());

        _mapperMock
            .Setup(m => m.Map<ClientOrderSummaryResponse>(insideRange))
            .Returns(new ClientOrderSummaryResponse { Id = insideRange.Id });

        var result = await _service.GetClientOrders(
            clientId,
            new GetClientOrdersRequest { DateFrom = dateFrom },
            clientId);

        var list = result.ToList();
        Assert.AreEqual(1, list.Count);
        Assert.AreEqual(insideRange.Id, list[0].Id);
    }

    [TestMethod]
    public async Task GetClientOrders_WhenOnlyDateToProvided_ShouldSkipDateRangeValidationAndFilter()
    {
        var clientId = Guid.NewGuid();
        var dateTo = new DateOnly(2026, 1, 31);

        var insideRange = new Order { ClientId = clientId, CreatedAt = new DateTime(2026, 1, 15) };
        var afterRange = new Order { ClientId = clientId, CreatedAt = new DateTime(2026, 2, 1) };
        var orders = new List<Order> { insideRange, afterRange };

        _orderRepositoryMock
            .Setup(r => r.GetAll(It.IsAny<Expression<Func<Order, bool>>>(), It.IsAny<Expression<Func<Order, object>>[]>()))
            .Returns(
                (Expression<Func<Order, bool>> pred, Expression<Func<Order, object>>[] _) =>
                    orders.Where(pred.Compile()).ToList());

        _mapperMock
            .Setup(m => m.Map<ClientOrderSummaryResponse>(insideRange))
            .Returns(new ClientOrderSummaryResponse { Id = insideRange.Id });

        var result = await _service.GetClientOrders(
            clientId,
            new GetClientOrdersRequest { DateTo = dateTo },
            clientId);

        var list = result.ToList();
        Assert.AreEqual(1, list.Count);
        Assert.AreEqual(insideRange.Id, list[0].Id);
    }
}
