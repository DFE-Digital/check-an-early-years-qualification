FROM otel/opentelemetry-collector-contrib:0.167.0
COPY src/Dfe.EarlyYearsQualification.Web/otel-config.yaml /etc/otelcol-contrib/config.yaml