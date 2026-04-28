variable "location" {
	description = "Azure region where resources are deployed"
	type        = string
	default     = "East US"
}

variable "resource_group_name" {
	description = "Resource group name"
	type        = string
}

variable "service_plan_name" {
	description = "App Service plan name"
	type        = string
}

variable "app_service_sku" {
	description = "SKU for the App Service plan"
	type        = string
	default     = "B1"
}

variable "frontend_web_app_name" {
	description = "Frontend Web App name"
	type        = string
}

variable "backend_web_app_name" {
	description = "Backend Web App name"
	type        = string
}

variable "sql_server_name" {
	description = "Azure SQL Server name"
	type        = string
}

variable "sql_database_name" {
	description = "Azure SQL Database name"
	type        = string
}

variable "sql_database_sku" {
	description = "Azure SQL Database SKU"
	type        = string
	default     = "Basic"
}

variable "sql_admin_login" {
	description = "SQL administrator login"
	type        = string
}

variable "sql_admin_password" {
	description = "SQL administrator password"
	type        = string
	sensitive   = true
}
