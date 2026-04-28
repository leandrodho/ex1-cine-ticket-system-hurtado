terraform {
	required_version = ">= 1.5.0"

	required_providers {
		azurerm = {
			source  = "hashicorp/azurerm"
			version = "~> 4.0"
		}
	}
}

provider "azurerm" {
	features {}
}

resource "azurerm_resource_group" "main" {
	name     = var.resource_group_name
	location = var.location
}

resource "azurerm_service_plan" "main" {
	name                = var.service_plan_name
	location            = azurerm_resource_group.main.location
	resource_group_name = azurerm_resource_group.main.name
	os_type             = "Linux"
	sku_name            = var.app_service_sku
}

resource "azurerm_linux_web_app" "frontend" {
	name                = var.frontend_web_app_name
	location            = azurerm_resource_group.main.location
	resource_group_name = azurerm_resource_group.main.name
	service_plan_id     = azurerm_service_plan.main.id
	https_only          = true

	site_config {
		always_on = true

		application_stack {
			node_version = "20-lts"
		}
	}
}

resource "azurerm_linux_web_app" "backend" {
	name                = var.backend_web_app_name
	location            = azurerm_resource_group.main.location
	resource_group_name = azurerm_resource_group.main.name
	service_plan_id     = azurerm_service_plan.main.id
	https_only          = true

	site_config {
		always_on = true

		application_stack {
			dotnet_version = "8.0"
		}
	}

	app_settings = {
		ASPNETCORE_ENVIRONMENT = "Production"
	}
}

resource "azurerm_mssql_server" "main" {
	name                         = var.sql_server_name
	resource_group_name          = azurerm_resource_group.main.name
	location                     = azurerm_resource_group.main.location
	version                      = "12.0"
	administrator_login          = var.sql_admin_login
	administrator_login_password = var.sql_admin_password
	minimum_tls_version          = "1.2"
}

resource "azurerm_mssql_database" "main" {
	name      = var.sql_database_name
	server_id = azurerm_mssql_server.main.id
	sku_name  = var.sql_database_sku
}
