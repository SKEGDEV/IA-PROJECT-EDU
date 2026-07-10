# 1.0 Middleware flow

flowchart TD
    Start([Start]) --> CatchReq["Catch request and validate Data Annotations from entry JSON vs DTO using a dictionary that matches endpoint with their DTO"]
    CatchReq --> IsJsonOk{"Data Annotations are valid?"}
    
    IsJsonOk -- No --> MakeErrorMsg["Make an error message to user with what's request is wrong like 'password don't have minimum length | First Name is required | etc...'"]
    MakeErrorMsg --> ThrowError["Throw error with message validation using error code: VAL000N depending on what field is wrong. All fields that require Data Annotations have their error code and message, forming an array like VAL001 | VAL002 | VAL000N"]
    ThrowError --> Return400["Returns standard response with errors and status code 400 bad request."]
    Return400 --> End([End])
    
    IsJsonOk -- Yes --> ContinueProcess["Continue with process functions, returns result to controller"]
    ContinueProcess --> IsErrorCatched{"Something wrong or catch an error?"}
    
    IsErrorCatched -- No --> ReturnControllerSuccess["Returns successful execution to caller"]
    ReturnControllerSuccess --> End
    
    IsErrorCatched -- Yes --> MakeStdResponse["Make standard response using custom exception's data that has status code, error user message and errors array. If none, default status code is 500 and default message code is AUT000"]
    MakeStdResponse --> ReturnErrorResponse["Returns response with errors using status code catched."]
    ReturnErrorResponse --> End

# 2.0 Create new story flow

flowchart TD
    Start([Start]) --> InsertData[Insert a new row using DTO for two tables if DTO has aceptation criteria]
    InsertData --> StdResp[Create standard response with data = null and success = true, with message OK001]
    StdResp --> Resp200[return response with status code 200]
    Resp200 --> End([End])

# 2.1 Create new story DTO request

```json
{
  "storyName": "satring", // is required without white spaces
  "storyDescription": "string", // that can be white spaces only 
  storyCriteria: criteria[] // that can be a empty array if that is empty only insert on userStory else insert also on storyCriteria
}
```

# 2.2 criteria DTO

```json
{
  "criteriaDescription": "string"
}
```

# 2.3 response message OK001 = "Resource created successfully"
