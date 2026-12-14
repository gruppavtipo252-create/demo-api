# Быстрая диагностика контейнера (лаба 6, дополнительное задание)
# Запуск: pwsh ./scripts/diag.ps1 demo-api-1
param(
    [Parameter(Mandatory)][string]$Container
)

function Section([string]$Title) { "`n=== $Title ===" }

Section "Статус и health"
docker inspect $Container --format 'Status={{.State.Status}}  Health={{if .State.Health}}{{.State.Health.Status}}{{else}}нет healthcheck{{end}}  StartedAt={{.State.StartedAt}}'
docker inspect $Container --format 'ExitCode(последний)={{.State.ExitCode}}  OOMKilled={{.State.OOMKilled}}  RestartPolicy={{.HostConfig.RestartPolicy.Name}}'

Section "RestartCount"
docker inspect $Container --format '{{.RestartCount}}'

Section "Память: лимит и текущее потребление"
$limit = docker inspect $Container --format '{{.HostConfig.Memory}}'
if ([int64]$limit -gt 0) { "Лимит из конфигурации: {0} MiB" -f ([int64]$limit / 1MB) } else { "Лимит не задан" }
docker stats --no-stream --format 'table {{.Name}}\t{{.MemUsage}}\t{{.MemPerc}}\t{{.CPUPerc}}' $Container

Section "Последние 20 строк логов"
docker logs --tail 20 $Container 2>&1

Section "События die/oom за 15 минут"
$events = docker events --since 15m --until 0s --filter "container=$Container" --filter event=die --filter event=oom `
    --format '{{.Time}} {{.Action}} exitCode={{index .Actor.Attributes "exitCode"}}'
if ($events) {
    $events | ForEach-Object {
        $p = $_ -split ' ', 2
        '{0:yyyy-MM-dd HH:mm:ss}  {1}' -f [DateTimeOffset]::FromUnixTimeSeconds([int64]$p[0]).ToLocalTime(), $p[1]
    }
} else {
    "Событий нет. Учтите: Docker хранит в памяти только ~256 последних событий; если на машине много"
    "контейнеров с healthcheck, история короче 15 минут — запускайте diag сразу после сбоя."
}
