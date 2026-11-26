using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infra.Migrations
{
    /// <inheritdoc />
    public partial class init : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AdminTbl",
                columns: table => new
                {
                    AdminID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FirstName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EmailID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MobileNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Password = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AdminTbl", x => x.AdminID);
                });

            migrationBuilder.CreateTable(
                name: "ArticleCategoryTbl",
                columns: table => new
                {
                    ArticleCategoryID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ArticleCategoryName = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ArticleCategoryTbl", x => x.ArticleCategoryID);
                });

            migrationBuilder.CreateTable(
                name: "CountryTbl",
                columns: table => new
                {
                    CountryID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CountryName = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CountryTbl", x => x.CountryID);
                });

            migrationBuilder.CreateTable(
                name: "DispatchAgencyTbl",
                columns: table => new
                {
                    DispatchAgencyID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AgencyName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Address = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EmailID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MobileNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ContactPerson = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DispatchAgencyTbl", x => x.DispatchAgencyID);
                });

            migrationBuilder.CreateTable(
                name: "ExpertTbl",
                columns: table => new
                {
                    ExpertID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FirstName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Address = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EmailID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MobileNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Password = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ProfileDescription = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ExpertTbl", x => x.ExpertID);
                });

            migrationBuilder.CreateTable(
                name: "MfgTbl",
                columns: table => new
                {
                    MfgID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MfgName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Address = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EmailID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MobileNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ContactPersonName = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MfgTbl", x => x.MfgID);
                });

            migrationBuilder.CreateTable(
                name: "ProductCategoryTbl",
                columns: table => new
                {
                    ProductCategoryID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProductCategoryName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ProductCategoryDesc = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductCategoryTbl", x => x.ProductCategoryID);
                });

            migrationBuilder.CreateTable(
                name: "StoreTbl",
                columns: table => new
                {
                    StoreID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StoreName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ContactPersonName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Address = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EmailID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MobileNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Password = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    StoreRegistrationDate = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StoreTbl", x => x.StoreID);
                });

            migrationBuilder.CreateTable(
                name: "UserTbl",
                columns: table => new
                {
                    UserID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FirstName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Address = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EmailID = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MobileNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Password = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserTbl", x => x.UserID);
                });

            migrationBuilder.CreateTable(
                name: "StateTbl",
                columns: table => new
                {
                    StateID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StateName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CountryID = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StateTbl", x => x.StateID);
                    table.ForeignKey(
                        name: "FK_StateTbl_CountryTbl_CountryID",
                        column: x => x.CountryID,
                        principalTable: "CountryTbl",
                        principalColumn: "CountryID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ArticleTbl",
                columns: table => new
                {
                    ArticleID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ArticleTitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ArticleTitleDesc = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ExpertID = table.Column<long>(type: "bigint", nullable: false),
                    PhotoPathFile = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ArticleCategoryID = table.Column<long>(type: "bigint", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ArticleTbl", x => x.ArticleID);
                    table.ForeignKey(
                        name: "FK_ArticleTbl_ArticleCategoryTbl_ArticleCategoryID",
                        column: x => x.ArticleCategoryID,
                        principalTable: "ArticleCategoryTbl",
                        principalColumn: "ArticleCategoryID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ArticleTbl_ExpertTbl_ExpertID",
                        column: x => x.ExpertID,
                        principalTable: "ExpertTbl",
                        principalColumn: "ExpertID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ProductTbl",
                columns: table => new
                {
                    ProductID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    StoreID = table.Column<long>(type: "bigint", nullable: false),
                    ProductName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ProductDesc = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ProductCategoryID = table.Column<long>(type: "bigint", nullable: false),
                    MfgID = table.Column<long>(type: "bigint", nullable: false),
                    ProductPhotoFile = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductTbl", x => x.ProductID);
                    table.ForeignKey(
                        name: "FK_ProductTbl_MfgTbl_MfgID",
                        column: x => x.MfgID,
                        principalTable: "MfgTbl",
                        principalColumn: "MfgID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProductTbl_ProductCategoryTbl_ProductCategoryID",
                        column: x => x.ProductCategoryID,
                        principalTable: "ProductCategoryTbl",
                        principalColumn: "ProductCategoryID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProductTbl_StoreTbl_StoreID",
                        column: x => x.StoreID,
                        principalTable: "StoreTbl",
                        principalColumn: "StoreID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ExpertQueryTbl",
                columns: table => new
                {
                    ExpertQueryID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    QueryTitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    QueryDescription = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UserID = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ExpertQueryTbl", x => x.ExpertQueryID);
                    table.ForeignKey(
                        name: "FK_ExpertQueryTbl_UserTbl_UserID",
                        column: x => x.UserID,
                        principalTable: "UserTbl",
                        principalColumn: "UserID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ProductOrderTbl",
                columns: table => new
                {
                    ProductOrderID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IsPaid = table.Column<bool>(type: "bit", nullable: false),
                    OrderDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UserID = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductOrderTbl", x => x.ProductOrderID);
                    table.ForeignKey(
                        name: "FK_ProductOrderTbl_UserTbl_UserID",
                        column: x => x.UserID,
                        principalTable: "UserTbl",
                        principalColumn: "UserID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "UserBabyTbl",
                columns: table => new
                {
                    UserBabyID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserID = table.Column<long>(type: "bigint", nullable: false),
                    BabyName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DateOfBirth = table.Column<DateOnly>(type: "date", nullable: false),
                    Gender = table.Column<long>(type: "bigint", nullable: false),
                    PhotoFilePath = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserBabyTbl", x => x.UserBabyID);
                    table.ForeignKey(
                        name: "FK_UserBabyTbl_UserTbl_UserID",
                        column: x => x.UserID,
                        principalTable: "UserTbl",
                        principalColumn: "UserID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CityTbl",
                columns: table => new
                {
                    CityID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CityName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StateID = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CityTbl", x => x.CityID);
                    table.ForeignKey(
                        name: "FK_CityTbl_StateTbl_StateID",
                        column: x => x.StateID,
                        principalTable: "StateTbl",
                        principalColumn: "StateID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "OfferTbl",
                columns: table => new
                {
                    OfferID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OfferTitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OfferPercentage = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ProductID = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OfferTbl", x => x.OfferID);
                    table.ForeignKey(
                        name: "FK_OfferTbl_ProductTbl_ProductID",
                        column: x => x.ProductID,
                        principalTable: "ProductTbl",
                        principalColumn: "ProductID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ProductRating",
                columns: table => new
                {
                    ProductRatingID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Rating = table.Column<int>(type: "int", nullable: false),
                    OfferPercentage = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ProductID = table.Column<long>(type: "bigint", nullable: false),
                    ProductDesc = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductRating", x => x.ProductRatingID);
                    table.ForeignKey(
                        name: "FK_ProductRating_ProductTbl_ProductID",
                        column: x => x.ProductID,
                        principalTable: "ProductTbl",
                        principalColumn: "ProductID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "QuerySolutionTbl",
                columns: table => new
                {
                    QuerySolutionID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ExpertQueryID = table.Column<long>(type: "bigint", nullable: false),
                    QuerySolutionDesc = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ExpertID = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_QuerySolutionTbl", x => x.QuerySolutionID);
                    table.ForeignKey(
                        name: "FK_QuerySolutionTbl_ExpertQueryTbl_ExpertQueryID",
                        column: x => x.ExpertQueryID,
                        principalTable: "ExpertQueryTbl",
                        principalColumn: "ExpertQueryID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_QuerySolutionTbl_ExpertTbl_ExpertID",
                        column: x => x.ExpertID,
                        principalTable: "ExpertTbl",
                        principalColumn: "ExpertID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "OrderComplaintTbl",
                columns: table => new
                {
                    OrderComplaintID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrderComplaintDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ComplaintTitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ComplaintDescription = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ProductOrderID = table.Column<long>(type: "bigint", nullable: false),
                    PhotoFilePath = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrderComplaintTbl", x => x.OrderComplaintID);
                    table.ForeignKey(
                        name: "FK_OrderComplaintTbl_ProductOrderTbl_ProductOrderID",
                        column: x => x.ProductOrderID,
                        principalTable: "ProductOrderTbl",
                        principalColumn: "ProductOrderID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "OrderDispatchTbl",
                columns: table => new
                {
                    OrderDispatchID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProductOrderID = table.Column<long>(type: "bigint", nullable: false),
                    OrderDispatchDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DispatchAgencyID = table.Column<long>(type: "bigint", nullable: false),
                    ExpectedReachDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DocketNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ContactPerson = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrderDispatchTbl", x => x.OrderDispatchID);
                    table.ForeignKey(
                        name: "FK_OrderDispatchTbl_DispatchAgencyTbl_DispatchAgencyID",
                        column: x => x.DispatchAgencyID,
                        principalTable: "DispatchAgencyTbl",
                        principalColumn: "DispatchAgencyID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_OrderDispatchTbl_ProductOrderTbl_ProductOrderID",
                        column: x => x.ProductOrderID,
                        principalTable: "ProductOrderTbl",
                        principalColumn: "ProductOrderID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ProductOrderDetailTbl",
                columns: table => new
                {
                    ProductOrderDetID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProductOrderID = table.Column<long>(type: "bigint", nullable: false),
                    ProductID = table.Column<long>(type: "bigint", nullable: false),
                    Qty = table.Column<int>(type: "int", nullable: false),
                    Price = table.Column<double>(type: "float", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductOrderDetailTbl", x => x.ProductOrderDetID);
                    table.ForeignKey(
                        name: "FK_ProductOrderDetailTbl_ProductOrderTbl_ProductOrderID",
                        column: x => x.ProductOrderID,
                        principalTable: "ProductOrderTbl",
                        principalColumn: "ProductOrderID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProductOrderDetailTbl_ProductTbl_ProductID",
                        column: x => x.ProductID,
                        principalTable: "ProductTbl",
                        principalColumn: "ProductID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ProductOrderPaymentTbl",
                columns: table => new
                {
                    ProductOrderPaymentID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProductOrderID = table.Column<long>(type: "bigint", nullable: false),
                    PaymentMode = table.Column<int>(type: "int", nullable: false),
                    PaymentDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PaymentAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductOrderPaymentTbl", x => x.ProductOrderPaymentID);
                    table.ForeignKey(
                        name: "FK_ProductOrderPaymentTbl_ProductOrderTbl_ProductOrderID",
                        column: x => x.ProductOrderID,
                        principalTable: "ProductOrderTbl",
                        principalColumn: "ProductOrderID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "UserBabyPhotoTbl",
                columns: table => new
                {
                    UserBabyPhotoID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserBabyID = table.Column<long>(type: "bigint", nullable: false),
                    PhotoTitle = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhotoDesc = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhotoFilePath = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserBabyPhotoTbl", x => x.UserBabyPhotoID);
                    table.ForeignKey(
                        name: "FK_UserBabyPhotoTbl_UserBabyTbl_UserBabyID",
                        column: x => x.UserBabyID,
                        principalTable: "UserBabyTbl",
                        principalColumn: "UserBabyID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CartTbl",
                columns: table => new
                {
                    CartID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ProductID = table.Column<long>(type: "bigint", nullable: false),
                    Qty = table.Column<long>(type: "bigint", nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    UserID = table.Column<long>(type: "bigint", nullable: false),
                    OfferID = table.Column<long>(type: "bigint", nullable: false),
                    OfferAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CartTbl", x => x.CartID);
                    table.ForeignKey(
                        name: "FK_CartTbl_OfferTbl_OfferID",
                        column: x => x.OfferID,
                        principalTable: "OfferTbl",
                        principalColumn: "OfferID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CartTbl_ProductTbl_ProductID",
                        column: x => x.ProductID,
                        principalTable: "ProductTbl",
                        principalColumn: "ProductID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CartTbl_UserTbl_UserID",
                        column: x => x.UserID,
                        principalTable: "UserTbl",
                        principalColumn: "UserID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "OrderComplaintSolutionTbl",
                columns: table => new
                {
                    OrderComplaintSolutionID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrderComplaintID = table.Column<long>(type: "bigint", nullable: false),
                    SolutionDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    SolutionDesc = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhotoFilePath = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrderComplaintSolutionTbl", x => x.OrderComplaintSolutionID);
                    table.ForeignKey(
                        name: "FK_OrderComplaintSolutionTbl_OrderComplaintTbl_OrderComplaintID",
                        column: x => x.OrderComplaintID,
                        principalTable: "OrderComplaintTbl",
                        principalColumn: "OrderComplaintID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "ProductOrderOfferTbl",
                columns: table => new
                {
                    ProductOrderOfferId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProductOrderDetID = table.Column<long>(type: "bigint", nullable: false),
                    OfferID = table.Column<long>(type: "bigint", nullable: false),
                    OfferPercentage = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    OfferAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProductOrderOfferTbl", x => x.ProductOrderOfferId);
                    table.ForeignKey(
                        name: "FK_ProductOrderOfferTbl_OfferTbl_OfferID",
                        column: x => x.OfferID,
                        principalTable: "OfferTbl",
                        principalColumn: "OfferID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ProductOrderOfferTbl_ProductOrderDetailTbl_ProductOrderDetID",
                        column: x => x.ProductOrderDetID,
                        principalTable: "ProductOrderDetailTbl",
                        principalColumn: "ProductOrderDetID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ArticleTbl_ArticleCategoryID",
                table: "ArticleTbl",
                column: "ArticleCategoryID");

            migrationBuilder.CreateIndex(
                name: "IX_ArticleTbl_ExpertID",
                table: "ArticleTbl",
                column: "ExpertID");

            migrationBuilder.CreateIndex(
                name: "IX_CartTbl_OfferID",
                table: "CartTbl",
                column: "OfferID");

            migrationBuilder.CreateIndex(
                name: "IX_CartTbl_ProductID",
                table: "CartTbl",
                column: "ProductID");

            migrationBuilder.CreateIndex(
                name: "IX_CartTbl_UserID",
                table: "CartTbl",
                column: "UserID");

            migrationBuilder.CreateIndex(
                name: "IX_CityTbl_StateID",
                table: "CityTbl",
                column: "StateID");

            migrationBuilder.CreateIndex(
                name: "IX_ExpertQueryTbl_UserID",
                table: "ExpertQueryTbl",
                column: "UserID");

            migrationBuilder.CreateIndex(
                name: "IX_OfferTbl_ProductID",
                table: "OfferTbl",
                column: "ProductID");

            migrationBuilder.CreateIndex(
                name: "IX_OrderComplaintSolutionTbl_OrderComplaintID",
                table: "OrderComplaintSolutionTbl",
                column: "OrderComplaintID");

            migrationBuilder.CreateIndex(
                name: "IX_OrderComplaintTbl_ProductOrderID",
                table: "OrderComplaintTbl",
                column: "ProductOrderID");

            migrationBuilder.CreateIndex(
                name: "IX_OrderDispatchTbl_DispatchAgencyID",
                table: "OrderDispatchTbl",
                column: "DispatchAgencyID");

            migrationBuilder.CreateIndex(
                name: "IX_OrderDispatchTbl_ProductOrderID",
                table: "OrderDispatchTbl",
                column: "ProductOrderID");

            migrationBuilder.CreateIndex(
                name: "IX_ProductOrderDetailTbl_ProductID",
                table: "ProductOrderDetailTbl",
                column: "ProductID");

            migrationBuilder.CreateIndex(
                name: "IX_ProductOrderDetailTbl_ProductOrderID",
                table: "ProductOrderDetailTbl",
                column: "ProductOrderID");

            migrationBuilder.CreateIndex(
                name: "IX_ProductOrderOfferTbl_OfferID",
                table: "ProductOrderOfferTbl",
                column: "OfferID");

            migrationBuilder.CreateIndex(
                name: "IX_ProductOrderOfferTbl_ProductOrderDetID",
                table: "ProductOrderOfferTbl",
                column: "ProductOrderDetID");

            migrationBuilder.CreateIndex(
                name: "IX_ProductOrderPaymentTbl_ProductOrderID",
                table: "ProductOrderPaymentTbl",
                column: "ProductOrderID");

            migrationBuilder.CreateIndex(
                name: "IX_ProductOrderTbl_UserID",
                table: "ProductOrderTbl",
                column: "UserID");

            migrationBuilder.CreateIndex(
                name: "IX_ProductRating_ProductID",
                table: "ProductRating",
                column: "ProductID");

            migrationBuilder.CreateIndex(
                name: "IX_ProductTbl_MfgID",
                table: "ProductTbl",
                column: "MfgID");

            migrationBuilder.CreateIndex(
                name: "IX_ProductTbl_ProductCategoryID",
                table: "ProductTbl",
                column: "ProductCategoryID");

            migrationBuilder.CreateIndex(
                name: "IX_ProductTbl_StoreID",
                table: "ProductTbl",
                column: "StoreID");

            migrationBuilder.CreateIndex(
                name: "IX_QuerySolutionTbl_ExpertID",
                table: "QuerySolutionTbl",
                column: "ExpertID");

            migrationBuilder.CreateIndex(
                name: "IX_QuerySolutionTbl_ExpertQueryID",
                table: "QuerySolutionTbl",
                column: "ExpertQueryID");

            migrationBuilder.CreateIndex(
                name: "IX_StateTbl_CountryID",
                table: "StateTbl",
                column: "CountryID");

            migrationBuilder.CreateIndex(
                name: "IX_UserBabyPhotoTbl_UserBabyID",
                table: "UserBabyPhotoTbl",
                column: "UserBabyID");

            migrationBuilder.CreateIndex(
                name: "IX_UserBabyTbl_UserID",
                table: "UserBabyTbl",
                column: "UserID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AdminTbl");

            migrationBuilder.DropTable(
                name: "ArticleTbl");

            migrationBuilder.DropTable(
                name: "CartTbl");

            migrationBuilder.DropTable(
                name: "CityTbl");

            migrationBuilder.DropTable(
                name: "OrderComplaintSolutionTbl");

            migrationBuilder.DropTable(
                name: "OrderDispatchTbl");

            migrationBuilder.DropTable(
                name: "ProductOrderOfferTbl");

            migrationBuilder.DropTable(
                name: "ProductOrderPaymentTbl");

            migrationBuilder.DropTable(
                name: "ProductRating");

            migrationBuilder.DropTable(
                name: "QuerySolutionTbl");

            migrationBuilder.DropTable(
                name: "UserBabyPhotoTbl");

            migrationBuilder.DropTable(
                name: "ArticleCategoryTbl");

            migrationBuilder.DropTable(
                name: "StateTbl");

            migrationBuilder.DropTable(
                name: "OrderComplaintTbl");

            migrationBuilder.DropTable(
                name: "DispatchAgencyTbl");

            migrationBuilder.DropTable(
                name: "OfferTbl");

            migrationBuilder.DropTable(
                name: "ProductOrderDetailTbl");

            migrationBuilder.DropTable(
                name: "ExpertQueryTbl");

            migrationBuilder.DropTable(
                name: "ExpertTbl");

            migrationBuilder.DropTable(
                name: "UserBabyTbl");

            migrationBuilder.DropTable(
                name: "CountryTbl");

            migrationBuilder.DropTable(
                name: "ProductOrderTbl");

            migrationBuilder.DropTable(
                name: "ProductTbl");

            migrationBuilder.DropTable(
                name: "UserTbl");

            migrationBuilder.DropTable(
                name: "MfgTbl");

            migrationBuilder.DropTable(
                name: "ProductCategoryTbl");

            migrationBuilder.DropTable(
                name: "StoreTbl");
        }
    }
}
